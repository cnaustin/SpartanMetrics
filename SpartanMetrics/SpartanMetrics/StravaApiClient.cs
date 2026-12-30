// ============================================================================
// File:        StravaApiClient.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Embedded WebView2 Strava session client that allows free and
//              subscribed Strava users to sign in once and sync their full or
//              incremental workout history directly in memory without API keys
//              or repeated manual archive exports.
// ============================================================================
using DocumentFormat.OpenXml.Presentation;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SpartanMetrics.GarminFitReader;
using Control = System.Windows.Forms.Control;

namespace SpartanMetrics {

    /// <summary>
    /// Manages persistent <see cref="WebView2"/> Strava session cookies and fetches paginated
    /// workout history directly from Strava's training activities endpoint in memory.
    /// </summary>
    internal static class StravaApiClient {
        private static readonly string StravaHost = string.Join(".", "www", "strava", "com");
        private static readonly string BaseUrl = $"https://{StravaHost}";
        private static readonly string TrainingLogUrl = $"{BaseUrl}/athlete/training";
        private static readonly string FeedEndpoint = $"{BaseUrl}/athlete/training_activities";

        private static readonly string AppDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics");

        /// <summary>
        /// Directory where <see cref="WebView2"/> stores encrypted per-user login cookies and session state.
        /// </summary>
        public static readonly string WebViewProfileDir = Path.Combine(AppDataDir, "WebView2Profile");

        private static readonly string CookiesCachePath = Path.Combine(AppDataDir, "strava_session_cookies.json");

        /// <summary>
        /// Represents a serialized browser cookie saved from an authenticated Strava session.
        /// </summary>
        private sealed class SavedCookie {

            /// <summary>
            /// Gets or sets the Name property.
            /// </summary>
            public string Name { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the Value property.
            /// </summary>
            public string Value { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the Domain property.
            /// </summary>
            public string Domain { get; set; } = string.Empty;

            /// <summary>
            /// Gets or sets the Path property.
            /// </summary>
            public string Path { get; set; } = "/";
        }

        /// <summary>
        /// Returns <c>true</c> if saved Strava session cookies exist locally on disk.
        /// </summary>
        public static bool HasSavedSession() => File.Exists(CookiesCachePath);

        /// <summary>
        /// Saves cookies extracted from <see cref="CoreWebView2CookieManager"/> so background startup
        /// syncs can query Strava without opening a visible browser window.
        /// </summary>
        public static async Task SaveCookiesFromWebViewAsync(CoreWebView2 coreWebView) {
            var cookies = await coreWebView.CookieManager.GetCookiesAsync(BaseUrl);
            var list = cookies.Select(c => new SavedCookie {
                Name = c.Name,
                Value = c.Value,
                Domain = c.Domain,
                Path = c.Path
            }).ToList();

            Directory.CreateDirectory(AppDataDir);
            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(CookiesCachePath, json);
        }

        /// <summary>
        /// Clears saved Strava session cookies if the session expires or the user signs out.
        /// </summary>
        public static void ClearSavedSession() {
            try {
                if(File.Exists(CookiesCachePath))
                    File.Delete(CookiesCachePath);
            }
            catch {
            }
        }

        /// <summary>
        /// Fetches Strava workouts using the saved <see cref="WebView2"/> session cookies.
        /// Stops pagination early when &lt;paramref name="knownActivityIds"/> is supplied and an
        /// already-cached activity ID is encountered.
        /// </summary>
        /// <param name="knownActivityIds">Optional set of Strava activity IDs already cached locally.</param>
        /// <param name="progress">Optional progress reporter updated during pagination.</param>
        /// <param name="token">Cancellation token used to abort the request.</param>
        /// <returns>A List of WorkoutSummary of fetched <see cref="WorkoutSummary"/> objects sorted newest first.</returns>
        public static async Task<System.Collections.Generic.List<WorkoutSummary>> FetchActivitiesWithSavedSessionAsync(
            HashSet<string>? knownActivityIds = null,
            IProgress<string>? progress = null,
            CancellationToken token = default) {
            if(!File.Exists(CookiesCachePath))
                throw new InvalidOperationException("No active Strava session found. Please sign in first.");

            var savedCookies = JsonSerializer.Deserialize<System.Collections.Generic.List<SavedCookie>>(File.ReadAllText(CookiesCachePath)) ?? new();

            if(savedCookies.Count == 0)
                throw new InvalidOperationException("Saved Strava session is empty. Please sign in again.");

            var cookieContainer = new CookieContainer();

            foreach(var c in savedCookies) {
                if(!string.IsNullOrWhiteSpace(c.Name)) {
                    string domain = string.IsNullOrWhiteSpace(c.Domain) ? ".strava.com" : c.Domain;
                    cookieContainer.Add(new Cookie(c.Name, c.Value, string.IsNullOrWhiteSpace(c.Path) ? "/" : c.Path, domain));
                }
            }

            using var handler = new HttpClientHandler {
                CookieContainer = cookieContainer,
                UseCookies = true,
                AllowAutoRedirect = false
            };
            using var http = new HttpClient(handler);
            http.DefaultRequestHeaders.TryAddWithoutValidation("X-Requested-With", "XMLHttpRequest");
            http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/javascript, */*; q=0.01");
            http.DefaultRequestHeaders.Referrer = new Uri(TrainingLogUrl);

            var results = new System.Collections.Generic.List<WorkoutSummary>();
            var seenIds = new HashSet<string>(StringComparer.Ordinal);
            int page = 1;
            const int perPage = 20;

            while(true) {
                token.ThrowIfCancellationRequested();
                progress?.Report($"Fetching Strava activities (page {page} — {results.Count} loaded)...");

                string url = $"{FeedEndpoint}?new_activity_only=false&page={page}&per_page={perPage}";
                using var response = await http.GetAsync(url, token);

                if(response.StatusCode == HttpStatusCode.Unauthorized ||
                    response.StatusCode == HttpStatusCode.Forbidden ||
                    response.StatusCode == HttpStatusCode.Redirect ||
                    response.StatusCode == HttpStatusCode.MovedPermanently) {
                    ClearSavedSession();
                    throw new UnauthorizedAccessException("Your Strava browser session has expired. Please sign in again.");
                }

                response.EnsureSuccessStatusCode();
                string json = await response.Content.ReadAsStringAsync(token);

                if(json.TrimStart().StartsWith("<")) {
                    ClearSavedSession();
                    throw new UnauthorizedAccessException("Strava redirected to the login page. Please sign in again.");
                }

                using var doc = JsonDocument.Parse(json);
                JsonElement modelsArray = default;

                if(doc.RootElement.ValueKind == JsonValueKind.Object &&
                    doc.RootElement.TryGetProperty("models", out var modelsProp) &&
                    modelsProp.ValueKind == JsonValueKind.Array) {
                    modelsArray = modelsProp;
                }
                else if(doc.RootElement.ValueKind == JsonValueKind.Array)
                    modelsArray = doc.RootElement;
                else
                    break;

                int count = 0;
                bool reachedKnown = false;

                foreach(JsonElement item in modelsArray.EnumerateArray()) {
                    count++;
                    WorkoutSummary? summary = MapTrainingActivity(item);

                    if(summary == null)
                        continue;

                    if(knownActivityIds != null && knownActivityIds.Contains(summary.StravaActivityId)) {
                        reachedKnown = true;
                        break;
                    }

                    if(seenIds.Add(summary.StravaActivityId))
                        results.Add(summary);
                }

                if(reachedKnown || count == 0)
                    break;

                page++;
                await Task.Delay(250, token);
            }

            return results.OrderByDescending(w => w.Date).ToList();
        }

        /// <summary>
        /// Maps a single Strava <c>training_activities</c> JSON item into a <see cref="WorkoutSummary"/>.
        /// </summary>
        private static WorkoutSummary? MapTrainingActivity(JsonElement item) {
            string id = item.TryGetProperty("id", out var idProp) ? idProp.ToString() : string.Empty;

            if(string.IsNullOrWhiteSpace(id))
                return null;

            DateTime startLocal = DateTime.MinValue;

            if(item.TryGetProperty("start_date_local_raw", out var rawUnix) && rawUnix.TryGetInt64(out long unix) && unix > 0)
                startLocal = DateTimeOffset.FromUnixTimeSeconds(unix).LocalDateTime;
            else if(item.TryGetProperty("start_time", out var stProp) && stProp.ValueKind == JsonValueKind.String) {
                string rawStr = stProp.GetString() ?? string.Empty;

                if(!DateTime.TryParse(rawStr, CultureInfo.CurrentCulture, DateTimeStyles.None, out startLocal))
                    DateTime.TryParse(rawStr, CultureInfo.InvariantCulture, DateTimeStyles.None, out startLocal);
            }

            string rawType = item.TryGetProperty("sport_type", out var spProp) && spProp.ValueKind == JsonValueKind.String
            ? spProp.GetString() ?? "Other"
            : item.TryGetProperty("type", out var tProp) && tProp.ValueKind == JsonValueKind.String
            ? tProp.GetString() ?? "Other"
            : "Other";
            string sport = NormalizeStravaSport(rawType);

            double meters = GetDouble(item, "distance_raw");

            if(meters <= 0)
                meters = GetDouble(item, "distance");

            if(meters <= 0 && item.TryGetProperty("distance", out var distStrProp) && distStrProp.ValueKind == JsonValueKind.String) {
                string rawDist = distStrProp.GetString() ?? string.Empty;
                string numPart = new string(rawDist.Where(c => char.IsDigit(c) || c == '.').ToArray());

                if(double.TryParse(numPart, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedDist)) {
                    if(rawDist.Contains("yd", StringComparison.OrdinalIgnoreCase))
                        meters = parsedDist * 0.9144;
                    else if(rawDist.Contains("km", StringComparison.OrdinalIgnoreCase))
                        meters = parsedDist * 1000.0;
                    else if(rawDist.Contains("mi", StringComparison.OrdinalIgnoreCase))
                        meters = parsedDist * 1609.344;
                    else
                        meters = parsedDist;
                }
            }

            double movingSec = GetDouble(item, "moving_time_raw");

            if(movingSec <= 0)
                movingSec = GetDouble(item, "elapsed_time_raw");

            double miles = meters * 0.000621371;
            double mph = movingSec > 0 ? miles / (movingSec / 3600.0) : 0;
            double pace = miles > 0 ? (movingSec / 60.0) / miles : 0;
            int ascentFeet = (int)Math.Round(GetDouble(item, "elevation_gain_raw") * 3.28084);
            int avgHr = (int)Math.Round(GetDouble(item, "average_heartrate"));
            int maxHr = (int)Math.Round(GetDouble(item, "max_heartrate"));
            int calories = (int)Math.Round(GetDouble(item, "calories"));
            string name = item.TryGetProperty("name", out var nameProp) && nameProp.ValueKind == JsonValueKind.String
            ? nameProp.GetString() ?? $"Strava_{id}"
            : $"Strava_{id}";

            return new WorkoutSummary {
                FileName = name,
                FullFilePath = string.Empty,
                StravaActivityId = id,
                Source = "Strava",
                Date = startLocal,
                Sport = sport,
                DistanceMiles = Math.Round(miles, 3),
                Duration = TimeSpan.FromSeconds(movingSec),
                AvgPaceMinPerMile = Math.Round(pace, 2),
                AvgSpeedMph = Math.Round(mph, 2),
                AvgHeartRate = avgHr,
                MaxHeartRate = maxHr,
                TotalAscentFeet = ascentFeet,
                Calories = calories
            };
        }

        /// <summary>
        /// Executes the GetDouble operation.
        /// </summary>
        /// <param name="item">The item parameter.</param>
        /// <param name="propName">The propName parameter.</param>
        /// <returns>The result of GetDouble.</returns>
        private static double GetDouble(JsonElement item, string propName) {
            if(item.TryGetProperty(propName, out var prop) && prop.ValueKind == JsonValueKind.Number)
                return prop.GetDouble();

            return 0;
        }

        /// <summary>
        /// Executes the NormalizeStravaSport operation.
        /// </summary>
        /// <param name="raw">The raw parameter.</param>
        /// <returns>The result of NormalizeStravaSport.</returns>
        private static string NormalizeStravaSport(string raw) {
            string lower = raw.ToLowerInvariant();

            if(lower.Contains("run"))
                return "Running";

            if(lower.Contains("ride") || lower.Contains("cycl") || lower.Contains("bik"))
                return "Cycling";

            if(lower.Contains("swim"))
                return "Swimming";

            if(lower.Contains("walk"))
                return "Walking";

            if(lower.Contains("hik"))
                return "Hiking";

            if(lower.Contains("weight") || lower.Contains("strength"))
                return "Strength Training";

            return raw;
        }
    }

    /// <summary>
    /// Embedded dialog allowing any Strava user to sign in with their free
    /// Strava account and sync their complete workout history directly into memory.
    /// </summary>
    internal sealed class StravaSyncDialogForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly WebView2 webView = new();
        private readonly Label lblStatus = new();
        private readonly Button btnSyncNow = new();
        private readonly Button btnCancel = new();

        /// <summary>
        /// Gets or sets the SyncedWorkouts property.
        /// </summary>
        public System.Collections.Generic.List<WorkoutSummary> SyncedWorkouts { get; private set; } = new();

        /// <summary>
        /// Initializes a new instance of the <see cref="StravaSyncDialogForm"/> class.
        /// </summary>
        /// <param name="appIcon">The appIcon parameter.</param>
        /// <param name="theme">The theme parameter.</param>
        /// <param name="darkMode">The darkMode parameter.</param>
        public StravaSyncDialogForm(Icon? appIcon, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);
            Text = "Sync Strava (Free Web Session — No Subscription Required)";
            FormBorderStyle = FormBorderStyle.Sizable;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(920, 680);
            Icon = appIcon;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            if(palette.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            var pnlBottom = new Panel {
                Dock = DockStyle.Bottom,
                Height = 52,
                BackColor = palette.PanelBg,
                Padding = new Padding(14, 10, 14, 10)
            };
            lblStatus.Text = "Sign in to Strava above, then click 'Sync All Activities' once your Training Log loads.";
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            lblStatus.ForeColor = palette.PanelTextFg;
            btnSyncNow.Text = "Sync All Activities";
            btnSyncNow.Dock = DockStyle.Right;
            btnSyncNow.Width = 145;
            btnSyncNow.FlatStyle = FlatStyle.Flat;
            btnSyncNow.BackColor = Color.FromArgb(252, 76, 2);
            btnSyncNow.ForeColor = Color.White;
            btnSyncNow.Click += async (s, e) => await CaptureSessionAndSyncAsync();
            btnCancel.Text = "Cancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Dock = DockStyle.Right;
            btnCancel.Width = 90;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.BackColor = palette.ControlBg;
            btnCancel.ForeColor = palette.TextFg;
            pnlBottom.Controls.Add(lblStatus);
            FormHelpDialog.ApplyToForm(this);
            pnlBottom.Controls.Add(btnSyncNow);
            FormHelpDialog.ApplyToForm(this);
            pnlBottom.Controls.Add(btnCancel);
            FormHelpDialog.ApplyToForm(this);
            webView.Dock = DockStyle.Fill;
            Controls.Add(webView);
            FormHelpDialog.ApplyToForm(this);
            Controls.Add(pnlBottom);
            FormHelpDialog.ApplyToForm(this);
            Shown += async (s, e) => await InitializeBrowserAsync();
        }

        /// <summary>
        /// Executes the InitializeBrowserAsync operation.
        /// </summary>
        private async Task InitializeBrowserAsync() {
            try {
                Directory.CreateDirectory(StravaApiClient.WebViewProfileDir);
                var env = await CoreWebView2Environment.CreateAsync(userDataFolder: StravaApiClient.WebViewProfileDir);
                await webView.EnsureCoreWebView2Async(env);
                string host = string.Join(".", "www", "strava", "com");
                var uri = new UriBuilder("https", host, -1, "athlete/training").Uri;
                webView.CoreWebView2.Navigate(uri.AbsoluteUri);
            }
            catch(Exception ex) {
                MessageBox.Show(this, $"WebView2 failed to initialize:\n{ex.Message}", "WebView2 Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Executes the CaptureSessionAndSyncAsync operation.
        /// </summary>
        private async Task CaptureSessionAndSyncAsync() {
            if(webView.CoreWebView2 == null)
                return;

            btnSyncNow.Enabled = false;
            var progress = new System.Progress<string>(msg => lblStatus.Text = msg);
            try {
                await StravaApiClient.SaveCookiesFromWebViewAsync(webView.CoreWebView2);
                SyncedWorkouts = await StravaApiClient.FetchActivitiesWithSavedSessionAsync(knownActivityIds: null, progress: progress);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch(Exception ex) {
                lblStatus.Text = "Please finish signing in to Strava first, then click Sync All Activities.";
                MessageBox.Show(this, ex.Message, "Strava Sync", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnSyncNow.Enabled = true;
            }
        }
    }
}

