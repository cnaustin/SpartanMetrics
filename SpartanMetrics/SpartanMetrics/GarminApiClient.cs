// ============================================================================
// File:        GarminApiClient.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Official Garmin Connect Personal API client for syncing all
//              historical workout summaries and streaming raw .FIT activity
//              data directly in memory without saving .FIT files locally.
//              Includes GarminSyncDialogForm for themed key management and
//              interactive progress reporting.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SpartanMetrics.GarminFitReader;

namespace SpartanMetrics {

    /// <summary>
    /// Communicates with the Garmin Connect Personal API to fetch paginated workout history,
    /// cache activity summaries locally, and stream raw <c>.FIT</c> files directly in memory.
    /// </summary>
    internal static class GarminApiClient {

        /// <summary>
        /// Hostname for the official Garmin Connect Personal API endpoints.
        /// </summary>
        private static readonly string ApiHost = string.Join(".", "personal", "connectapi", "garmin", "com");

        /// <summary>
        /// Endpoint used to exchange a Personal API Key for a 24-hour OAuth2 Bearer access token.
        /// </summary>
        private static readonly string TokenUrl = $"https://{ApiHost}/personalapitoken-service/personal-api/personal-api-key/token";

        /// <summary>
        /// Paginated endpoint used to retrieve historical Garmin Connect activity summaries.
        /// </summary>
        private static readonly string ActivityListUrl = $"https://{ApiHost}/activitylist-service/activities/search/activities";

        /// <summary>
        /// Base endpoint used to download raw <c>.FIT</c> activity payloads by activity ID.
        /// </summary>
        private static readonly string FitDownloadBaseUrl = $"https://{ApiHost}/download-service/files/activity";

        /// <summary>
        /// Per-user local application data directory (<c>%AppData%\SpartanMetrics</c>).
        /// </summary>
        private static readonly string AppDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics");

        /// <summary>
        /// File path where the user's Garmin Personal API Key is stored locally.
        /// </summary>
        private static readonly string ApiKeyPath = Path.Combine(AppDataDir, "garmin_api_key.txt");

        /// <summary>
        /// File path where synced Garmin activity summaries are cached as JSON for fast startup loading.
        /// </summary>
        private static readonly string GarminCachePath = Path.Combine(AppDataDir, "garmin_workouts.json");

        /// <summary>
        /// Shared HTTP client instance reused across token exchanges, activity queries, and <c>.FIT</c> downloads.
        /// </summary>
        private static readonly HttpClient SharedHttp = new();

        /// <summary>
        /// In-memory cached OAuth2 Bearer token exchanged from the user's Personal API Key.
        /// </summary>
        private static string cachedBearerToken = string.Empty;

        /// <summary>
        /// UTC expiration timestamp for <see cref="cachedBearerToken"/>.
        /// </summary>
        private static DateTime tokenExpiresUtc = DateTime.MinValue;

        /// <summary>
        /// Loads the user's saved Garmin Personal API Key from local application data, if present.
        /// </summary>
        /// <returns>The trimmed API key string, or <see cref="string.Empty"/> if none has been saved.</returns>
        public static string LoadSavedApiKey() {
            try {
                if(File.Exists(ApiKeyPath))
                    return File.ReadAllText(ApiKeyPath).Trim();
            }
            catch {
            }
            return string.Empty;
        }

        /// <summary>
        /// Persists the user's Garmin Personal API Key to their local Windows application data folder.
        /// </summary>
        /// <param name="apiKey">The Garmin Connect Personal API Key to save.</param>
        public static void SaveApiKey(string apiKey) {
            try {
                Directory.CreateDirectory(AppDataDir);
                File.WriteAllText(ApiKeyPath, apiKey.Trim());
            }
            catch {
            }
        }

        /// <summary>
        /// Loads previously synced Garmin API workout summaries from local application data.
        /// </summary>
        /// <returns>A List of WorkoutSummary of cached <see cref="WorkoutSummary"/> entries, or an empty List of WorkoutSummary if none exist.</returns>
        public static System.Collections.Generic.List<WorkoutSummary> LoadCachedWorkouts() {
            try {
                if(File.Exists(GarminCachePath)) {
                    string json = File.ReadAllText(GarminCachePath);
                    return JsonSerializer.Deserialize<System.Collections.Generic.List<WorkoutSummary>>(json) ?? new();
                }
            }
            catch {
            }
            return new();
        }

        /// <summary>
        /// Saves synced Garmin API workout summaries to local application data for instant startup loading.
        /// </summary>
        /// <param name="workouts">The collection of workouts from which API-synced Garmin sessions are persisted.</param>
        public static void SaveCachedWorkouts(IEnumerable<WorkoutSummary> workouts) {
            try {
                Directory.CreateDirectory(AppDataDir);
                var apiOnly = workouts
                .Where(w => w.Source == "Garmin" && !string.IsNullOrEmpty(w.GarminActivityId))
                .ToList();
                string json = JsonSerializer.Serialize(apiOnly, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(GarminCachePath, json);
            }
            catch {
            }
        }

        /// <summary>
        /// Exchanges the Garmin Personal API Key for a 24-hour OAuth2 Bearer access token.
        /// Supports both raw JWT string responses (e.g., <c>eyJ...</c>) and JSON token objects.
        /// </summary>
        /// <param name="apiKey">The user's Garmin Connect Personal API Key.</param>
        /// <param name="token">Cancellation token used to abort the HTTP request.</param>
        /// <returns>A valid OAuth2 Bearer access token string.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the Garmin token endpoint returns a non-success HTTP status code or an empty token.
        /// </exception>
        private static async Task<string> GetAccessTokenAsync(string apiKey, CancellationToken token) {
            if(!string.IsNullOrEmpty(cachedBearerToken) && DateTime.UtcNow < tokenExpiresUtc)
                return cachedBearerToken;

            using var request = new HttpRequestMessage(HttpMethod.Post, TokenUrl);
            request.Headers.TryAddWithoutValidation("Authorization", $"ApiKey {apiKey.Trim()}");

            using var response = await SharedHttp.SendAsync(request, token);
            string body = (await response.Content.ReadAsStringAsync(token)).Trim();

            if(!response.IsSuccessStatusCode)
                throw new InvalidOperationException($"Garmin token request failed ({(int)response.StatusCode}): {body}");

            string accessToken;
            int expiresIn = 86400;

            if(body.StartsWith("{")) {
                using var doc = JsonDocument.Parse(body);
                accessToken = doc.RootElement.TryGetProperty("access_token", out var tokProp)
                ? tokProp.GetString() ?? string.Empty
                : string.Empty;

                if(doc.RootElement.TryGetProperty("expires_in", out var expProp) && expProp.TryGetInt32(out int sec))
                    expiresIn = sec;
            }

            accessToken = body.Trim('"');

            if(string.IsNullOrWhiteSpace(accessToken))
                throw new InvalidOperationException("Garmin token response did not include an access token.");

            cachedBearerToken = accessToken;
            tokenExpiresUtc = DateTime.UtcNow.AddSeconds(Math.Max(60, expiresIn - 120));
            return cachedBearerToken;
        }

        /// <summary>
        /// Pages backward through all historical Garmin Connect activities in batches of 100
        /// and maps them into <see cref="WorkoutSummary"/> objects sorted newest first.
        /// </summary>
        /// <param name="apiKey">The user's Garmin Connect Personal API Key.</param>
        /// <param name="progress">Optional progress reporter updated with the current batch range.</param>
        /// <param name="token">Cancellation token used to abort the sync operation.</param>
        /// <returns>A List of WorkoutSummary of all fetched <see cref="WorkoutSummary"/> entries sorted descending by date.</returns>
        /// <exception cref="InvalidOperationException">
        /// Thrown when the Garmin activity List of WorkoutSummary endpoint returns a non-success HTTP status code.
        /// </exception>
        public static async Task<System.Collections.Generic.List<WorkoutSummary>> FetchAllActivitiesAsync(
            string apiKey,
            IProgress<string>? progress = null,
            CancellationToken token = default) {
            string bearer = await GetAccessTokenAsync(apiKey, token);
            var results = new System.Collections.Generic.List<WorkoutSummary>();
            int start = 0;
            const int limit = 100;

            while(true) {
                token.ThrowIfCancellationRequested();
                progress?.Report($"Fetching Garmin activities {start + 1} – {start + limit}...");
                using var request = new HttpRequestMessage(HttpMethod.Get, $"{ActivityListUrl}?start={start}&limit={limit}");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);
                using var response = await SharedHttp.SendAsync(request, token);
                string json = await response.Content.ReadAsStringAsync(token);

                if(!response.IsSuccessStatusCode)
                    throw new InvalidOperationException($"Garmin activity fetch failed ({(int)response.StatusCode}): {json}");
                using var doc = JsonDocument.Parse(json);

                if(doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
                    break;
                int batchCount = 0;

                foreach(JsonElement item in doc.RootElement.EnumerateArray()) {
                    batchCount++;
                    WorkoutSummary? summary = MapJsonActivity(item);

                    if(summary != null)
                        results.Add(summary);
                }

                if(batchCount < limit)
                    break;
                start += limit;
            }

            return results.OrderByDescending(w => w.Date).ToList();
        }

        /// <summary>
        /// Incrementally fetches only new Garmin Connect activities that are not yet present in
        /// &lt;paramref name="existingActivityIds"/>, stopping pagination as soon as an already-cached
        /// activity ID is encountered so startup syncs complete in a single request.
        /// </summary>
        /// <param name="apiKey">The user's Garmin Connect Personal API Key.</param>
        /// <param name="existingActivityIds">Set of Garmin activity IDs already loaded in memory.</param>
        /// <param name="token">Cancellation token used to abort the background request.</param>
        /// <returns>A List of WorkoutSummary of newly discovered <see cref="WorkoutSummary"/> entries sorted newest first.</returns>
        public static async Task<System.Collections.Generic.List<WorkoutSummary>> FetchNewActivitiesAsync(
            string apiKey,
            HashSet<string> existingActivityIds,
            CancellationToken token = default) {
            string bearer = await GetAccessTokenAsync(apiKey, token);
            var newResults = new System.Collections.Generic.List<WorkoutSummary>();
            int start = 0;
            const int limit = 100;

            while(true) {
                token.ThrowIfCancellationRequested();

                using var request = new HttpRequestMessage(HttpMethod.Get, $"{ActivityListUrl}?start={start}&limit={limit}");
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);

                using var response = await SharedHttp.SendAsync(request, token);

                if(!response.IsSuccessStatusCode)
                    break;

                string json = await response.Content.ReadAsStringAsync(token);
                using var doc = JsonDocument.Parse(json);

                if(doc.RootElement.ValueKind != JsonValueKind.Array || doc.RootElement.GetArrayLength() == 0)
                    break;

                int batchCount = 0;
                bool reachedKnownActivity = false;

                foreach(JsonElement item in doc.RootElement.EnumerateArray()) {
                    batchCount++;
                    WorkoutSummary? summary = MapJsonActivity(item);

                    if(summary == null)
                        continue;

                    if(existingActivityIds.Contains(summary.GarminActivityId)) {
                        reachedKnownActivity = true;
                        break;
                    }

                    newResults.Add(summary);
                }

                if(reachedKnownActivity || batchCount < limit)
                    break;

                start += limit;
            }

            return newResults.OrderByDescending(w => w.Date).ToList();
        }

        /// <summary>
        /// Downloads the raw .FIT payload (or zipped .FIT archive) for a specific Garmin activity ID
        /// directly into memory and decodes its lap splits and GPS trackpoints without writing files to disk.
        /// </summary>
        /// <param name="apiKey">The user's Garmin Connect Personal API Key.</param>
        /// <param name="activityId">The unique Garmin Connect activity identifier.</param>
        /// <param name="token">Cancellation token used to abort the download.</param>
        /// <returns>
        /// A populated <see cref="WorkoutDetails"/> instance containing lap splits and GPS coordinates,
        /// or an empty <see cref="WorkoutDetails"/> if unavailable.
        /// </returns>
        public static async Task<WorkoutDetails> FetchWorkoutDetailsInMemoryAsync(
            string apiKey,
            string activityId,
            CancellationToken token = default) {
            if(string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(activityId))
                return new WorkoutDetails();

            string bearer = await GetAccessTokenAsync(apiKey, token);
            using var request = new HttpRequestMessage(HttpMethod.Get, $"{FitDownloadBaseUrl}/{activityId}");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bearer);

            using var response = await SharedHttp.SendAsync(request, token);

            if(!response.IsSuccessStatusCode)
                return new WorkoutDetails();

            byte[] payload = await response.Content.ReadAsByteArrayAsync(token);

            if(payload.Length < 4)
                return new WorkoutDetails();

            if(payload[0] == 0x50 && payload[1] == 0x4B) {
                using var zipStream = new MemoryStream(payload);
                using var archive = new ZipArchive(zipStream, ZipArchiveMode.Read);
                var fitEntry = archive.Entries.FirstOrDefault(e => e.Name.EndsWith(".fit", StringComparison.OrdinalIgnoreCase));

                if(fitEntry == null)
                    return new WorkoutDetails();

                using var entryStream = fitEntry.Open();
                using var fitMemory = new MemoryStream();
                await entryStream.CopyToAsync(fitMemory, token);
                fitMemory.Position = 0;
                return GarminFitReader.LoadWorkoutDetails(fitMemory);
            }

            using var rawFitStream = new MemoryStream(payload);
            return GarminFitReader.LoadWorkoutDetails(rawFitStream);
        }

        /// <summary>
        /// Maps a single Garmin Connect JSON activity object into a normalized <see cref="WorkoutSummary"/>.
        /// </summary>
        /// <param name="item">The <see cref="JsonElement"/> representing a single activity from the Garmin Connect API response.</param>
        /// <returns>
        /// A populated <see cref="WorkoutSummary"/> if the JSON contains valid activity data; otherwise, <see langword="null"/>.
        /// </returns>
        private static WorkoutSummary? MapJsonActivity(JsonElement item) {
            string activityId = item.TryGetProperty("activityId", out var idProp)
            ? idProp.ToString()
            : string.Empty;

            if(string.IsNullOrWhiteSpace(activityId))
                return null;

            DateTime startLocal = DateTime.MinValue;

            if(item.TryGetProperty("startTimeLocal", out var timeProp) && timeProp.ValueKind == JsonValueKind.String)
                DateTime.TryParse(timeProp.GetString(), out startLocal);

            string rawTypeKey = "Other";

            if(item.TryGetProperty("activityType", out var typeObj) &&
                typeObj.ValueKind == JsonValueKind.Object &&
                typeObj.TryGetProperty("typeKey", out var keyProp)) {
                rawTypeKey = keyProp.GetString() ?? "Other";
            }
            string sportName = NormalizeApiSportName(rawTypeKey);
            double meters = GetDouble(item, "distance");
            double seconds = GetDouble(item, "duration");
            double miles = meters * 0.000621371;
            double mph = seconds > 0 ? miles / (seconds / 3600.0) : 0;
            double pace = miles > 0 ? (seconds / 60.0) / miles : 0;
            int avgHr = (int)Math.Round(GetDouble(item, "averageHR"));
            int maxHr = (int)Math.Round(GetDouble(item, "maxHR"));
            int cadence = (int)Math.Round(GetDouble(item, "averageRunningCadenceInStepsPerMinute"));

            if(cadence == 0)
                cadence = (int)Math.Round(GetDouble(item, "averageBikingCadenceInRevPerMinute"));

            int ascentFeet = (int)Math.Round(GetDouble(item, "elevationGain") * 3.28084);
            int calories = (int)Math.Round(GetDouble(item, "calories"));
            double aerobicTe = Math.Round(GetDouble(item, "aerobicTrainingEffect"), 1);
            string activityName = item.TryGetProperty("activityName", out var nameProp) && nameProp.ValueKind == JsonValueKind.String
            ? nameProp.GetString() ?? $"{activityId}.fit"
            : $"{activityId}.fit";
            return new WorkoutSummary {
                FileName = activityName,
                FullFilePath = string.Empty,
                GarminActivityId = activityId,
                Source = "Garmin",
                Date = startLocal,
                Sport = sportName,
                DistanceMiles = Math.Round(miles, 2),
                Duration = TimeSpan.FromSeconds(seconds),
                AvgPaceMinPerMile = Math.Round(pace, 2),
                AvgSpeedMph = Math.Round(mph, 2),
                AvgHeartRate = avgHr,
                MaxHeartRate = maxHr,
                AvgCadence = cadence,
                TotalAscentFeet = ascentFeet,
                Calories = calories,
                AerobicTrainingEffect = aerobicTe
            };
        }

        /// <summary>
        /// Safely extracts a <see cref="double"/> value from a <see cref="JsonElement"/> property by name.
        /// </summary>
        /// <param name="item">The parent <see cref="JsonElement"/> containing the target property.</param>
        /// <param name="propertyName">The JSON property key to look up.</param>
        /// <returns>
        /// The parsed <see cref="double"/> value if the property exists and is numeric; otherwise, <c>0.0</c>.
        /// </returns>
        private static double GetDouble(JsonElement item, string propertyName) {
            if(item.TryGetProperty(propertyName, out var prop) && prop.ValueKind == JsonValueKind.Number)
                return prop.GetDouble();

            return 0;
        }

        /// <summary>
        /// Converts Garmin Connect's snake_case typeKey values (such as trail_running or
        /// lap_swimming) into standard SpartanMetrics sport categories.
        /// The raw activity type key string returned by Garmin Connect.
        /// A normalized sport display name.
        /// </summary>
        private static string NormalizeApiSportName(string typeKey) {
            // Strip Garmin's "_v2" / " v2" version suffixes before normalizing
            string cleanKey = System.Text.RegularExpressions.Regex.Replace(
                typeKey,
                @"[\s_]+v\d+$",
                string.Empty,
                System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();

            string lower = cleanKey.ToLowerInvariant();

            if(lower.Contains("run"))
                return "Running";

            if(lower.Contains("cycl") || lower.Contains("bik"))
                return "Cycling";

            if(lower.Contains("swim"))
                return "Swimming";

            if(lower.Contains("walk"))
                return "Walking";

            if(lower.Contains("hik"))
                return "Hiking";

            if(lower.Contains("strength"))
                return "Strength Training";

            if(lower.Contains("ski") || lower.Contains("snowboard"))
                return "Skiing / Snowboarding";

            if(lower.Contains("kayak") || lower.Contains("row") || lower.Contains("paddl"))
                return "Kayaking / Paddling";

            return System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(cleanKey.Replace('_', ' '));
        }
    }

    /// <summary>
    /// Provides a modal dialog window for authenticating and syncing workouts from Garmin Connect.
    /// </summary>
    internal sealed class GarminSyncDialogForm : Form {
        /// <summary>
        /// Sets a Desktop Window Manager (DWM) attribute to enable dark title bars when Dark Mode is active.
        /// </summary>
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly TextBox txtApiKey = new();
        private readonly Label lblStatus = new();
        private readonly Button btnSync = new();
        private readonly Button btnCancel = new();

        /// <summary>
        /// Gets the List of WorkoutSummary of  objects retrieved during the completed sync operation.
        /// </summary>
        public System.Collections.Generic.List<WorkoutSummary> SyncedWorkouts { get; private set; } = new();

        /// <summary>
        /// Initializes a new instance of the  class styled with the active dashboard theme.
        /// The application icon displayed in the dialog title bar.
        /// The active .
        /// True if Dark Mode is currently enabled; otherwise false.
        /// </summary>
        public GarminSyncDialogForm(Icon? appIcon, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Text = "Sync Garmin Connect (Personal API)";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(540, 290);
            Icon = appIcon;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            if(palette.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            var lblInstructions = new Label {
                Text = "Paste your Garmin Connect Personal API Key below.",
                Location = new Point(20, 46),
                Size = new Size(420, 22),
                ForeColor = palette.TextFg
            };
            var btnHelp = FormHelpDialog.CreateHelpButton(
                this,
                palette,
                "Garmin Connect Sync — Help & Working Example",
                "Garmin Connect (Personal API) — Direct In-Memory Sync Guide",
                "STEP-BY-STEP INSTRUCTIONS\r\n" +
                "--------------------------------------------------------------------\r\n" +
                "1. Click 'Open Garmin Connect Account Settings to create a Personal API Key.' at the top of the dialog.\r\n\r\n" +
                "2. Under Personal API Key, click Create Key, choose an expiration window (e.g., 90 or 365 days), and copy the generated token.\r\n\r\n" +
                "3. Paste the token into the Personal API Key box (use 'Show API Key' to verify no leading or trailing spaces were copied).\r\n\r\n" +
                "4. Click 'Sync All Activities' to fetch your activity list and stream new workouts into SpartanMetrics.\r\n\r\n" +
                "WORKING EXAMPLE\r\n" +
                "--------------------------------------------------------------------\r\n" +
                "• Scenario: You finished a 15.82-mile morning run on your Garmin watch and synced it via Garmin Connect Mobile.\r\n\r\n" +
                "• Action: Open Apps & Devices > Sync Garmin Connect (API)..., paste your Personal API Key, and click 'Sync All Activities'.\r\n\r\n" +
                "• Result: SpartanMetrics fetches your activity history, skips workouts already cached by GarminActivityId, streams the new 15.82 mi run in memory, and displays:\r\n" +
                "    \"Synced 142 Garmin workout(s) (1 new).\"\r\n" +
                "  Selecting the row immediately renders the HR-zone GPS route and elevation profile without saving a .FIT file to disk.\r\n\r\n" +
                "CLOUD API SYNC VS. LOCAL .FIT FOLDER\r\n" +
                "--------------------------------------------------------------------\r\n" +
                "• Sync Garmin Connect (API)... (Cloud / Online): Pulls activities directly from Garmin Connect over HTTPS using a Personal API Key—no local .FIT files are saved to your PC.\r\n\r\n" +
                "• Load Garmin .FIT Folder... (Local / Offline): Scans existing .FIT files stored on your hard drive or USB-connected watch (GARMIN\\Activity) and saves that folder as your default.\r\n\r\n" +
                "• Using Both Together: SpartanMetrics deduplicates workouts automatically, so you can load historical .FIT archives from disk and use Cloud API Sync going forward.\r\n\r\n" + "TROUBLESHOOTING\r\n" +
                "--------------------------------------------------------------------\r\n" +
                "• 401 Unauthorized / Expired Key: Personal API Keys expire after your chosen window—generate a new key in Garmin Connect Account Settings and re-paste it.\r\n\r\n" +
                "• Duplicate Prevention: Existing workouts matched by GarminActivityId are automatically skipped."
            );
            btnHelp.Location = new Point(ClientSize.Width - btnHelp.Width - 16, 14);
            btnHelp.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Controls.Add(btnHelp);
            FormHelpDialog.ApplyToForm(this);
            btnHelp.BringToFront();
            var lnkGetKey = new LinkLabel {
                Text = "Open Garmin Connect Account Settings to create a Personal API Key.",
                Location = new Point(20, 18),
                AutoSize = true,
                TabStop = true,
                LinkBehavior = LinkBehavior.HoverUnderline,
                LinkColor = (theme == AppTheme.AekAthens && !darkMode) || (theme == AppTheme.Spartathlon && darkMode)
                ? palette.TextFg
                : palette.PrimaryAccent,
                ActiveLinkColor = Color.DodgerBlue
            };
            lnkGetKey.LinkArea = new LinkArea(0, lnkGetKey.Text.Length);
            lnkGetKey.LinkClicked += (s, e) => {
                try {
                    string webHost = string.Join(".", "connect", "garmin", "com");
                    var uri = new UriBuilder("https", webHost, -1, "modern/settings/accountInformation").Uri;
                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                        FileName = uri.AbsoluteUri,
                        UseShellExecute = true
                    });
                }
                catch(Exception ex) {
                    MessageBox.Show(this, ex.Message, "Unable to Open Browser", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
            var lblKey = new Label {
                Text = "Personal API Key:",
                Location = new Point(20, 92),
                AutoSize = true
            };
            txtApiKey.Location = new Point(20, 114);
            txtApiKey.Size = new Size(500, 26);
            txtApiKey.UseSystemPasswordChar = true;
            txtApiKey.BackColor = palette.ControlBg;
            txtApiKey.ForeColor = palette.TextFg;
            txtApiKey.Text = GarminApiClient.LoadSavedApiKey();
            var chkShowKey = new CheckBox {
                Text = "Show API Key",
                Location = new Point(20, 148),
                AutoSize = true
            };
            chkShowKey.CheckedChanged += (s, e) => txtApiKey.UseSystemPasswordChar = !chkShowKey.Checked;
            lblStatus.Text = "Ready to sync.";
            lblStatus.Location = new Point(20, 185);
            lblStatus.Size = new Size(500, 24);
            lblStatus.ForeColor = palette.MutedFg;
            btnSync.Text = "Sync All Activities";
            btnSync.Location = new Point(286, 236);
            btnSync.Size = new Size(130, 32);
            btnSync.FlatStyle = FlatStyle.Flat;
            btnSync.BackColor = palette.SecondaryAccent;
            btnSync.ForeColor = Color.White;
            btnSync.Click += async (s, e) => await RunSyncAsync();
            btnCancel.Text = "Cancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(424, 236);
            btnCancel.Size = new Size(96, 32);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = palette.ControlBg;
            btnCancel.ForeColor = palette.TextFg;
            AcceptButton = btnSync;
            CancelButton = btnCancel;
            Controls.AddRange(new Control[] {
                    lblInstructions, lnkGetKey, lblKey, txtApiKey, chkShowKey, lblStatus, btnSync, btnCancel
            });
            FormHelpDialog.ApplyToForm(this);
        }

        /// <summary>
        /// Validates the entered API key, saves it locally, fetches all historical Garmin workouts,
        /// caches them to disk, and closes the dialog with .
        /// </summary>
        private async Task RunSyncAsync() {
            string key = txtApiKey.Text.Trim();

            if(string.IsNullOrWhiteSpace(key)) {
                MessageBox.Show(this, "Please paste your Garmin Personal API Key first.", "Missing API Key", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnSync.Enabled = false;
            txtApiKey.Enabled = false;
            var progress = new Progress<string>(msg => lblStatus.Text = msg);

            try {
                GarminApiClient.SaveApiKey(key);
                SyncedWorkouts = await GarminApiClient.FetchAllActivitiesAsync(key, progress);
                GarminApiClient.SaveCachedWorkouts(SyncedWorkouts);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch(Exception ex) {
                lblStatus.Text = "Sync failed.";
                MessageBox.Show(this, ex.Message, "Garmin Sync Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSync.Enabled = true;
                txtApiKey.Enabled = true;
            }
        }
    }
}

