// ============================================================================
// File:        UltraSignupClient.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 23, 2026
// Description: Retrieves, parses, normalizes, and caches official race results
//              and Personal Records (PRs) from UltraSignup via direct runner
//              name lookup with a WebView2 browser fallback.
// ============================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace SpartanMetrics {

    /// <summary>
    /// Represents a single official race finish retrieved from UltraSignup.
    /// </summary>
    public sealed class UltraSignupRaceResult {

        /// <summary>
        /// Gets or sets the runner profile header (name, age, city/state) associated with this result.
        /// </summary>
        public string RunnerProfile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the official event name.
        /// </summary>
        public string EventName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the race calendar date.
        /// </summary>
        public DateTime RaceDate {
            get; set;
        }

        /// <summary>
        /// Gets or sets the raw distance or timed-event label reported by UltraSignup (for example, "50K" or "100 Miles").
        /// </summary>
        public string RawDistance { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the normalized PR bucket category (for example, "50K", "50 Mile", "100K", "100 Mile", or "24 Hour").
        /// </summary>
        public string DistanceCategory { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the converted race distance in miles (0 when unknown).
        /// </summary>
        public double DistanceMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the event is a fixed-time race (for example, 12H or 24H)
        /// where PRs are ranked by maximum distance rather than fastest finish time.
        /// </summary>
        public bool IsFixedTimeEvent {
            get; set;
        }

        /// <summary>
        /// Gets or sets the official chip finish duration.
        /// </summary>
        public TimeSpan FinishTime {
            get; set;
        }

        /// <summary>
        /// Gets or sets the formatted finish time string from UltraSignup.
        /// </summary>
        public string FormattedFinishTime { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the overall placement string (for example, "12 / 145").
        /// </summary>
        public string OverallPlace { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the gender placement string.
        /// </summary>
        public string GenderPlace { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UltraSignup runner rank percentage for the event.
        /// </summary>
        public double RankPercent {
            get; set;
        }
    }

    /// <summary>
    /// Holds persisted UltraSignup runner search preferences and cached race results.
    /// </summary>
    public sealed class UltraSignupCacheStore {

        /// <summary>
        /// Gets or sets the runner's first name used for UltraSignup lookups.
        /// </summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the runner's last name used for UltraSignup lookups.
        /// </summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the selected runner profile header when multiple runners share the same name.
        /// </summary>
        public string SelectedRunnerProfile { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the UTC timestamp of the last successful UltraSignup sync.
        /// </summary>
        public DateTime LastSyncedUtc {
            get; set;
        }

        /// <summary>
        /// Gets or sets all cached official UltraSignup race results.
        /// </summary>
        public List<UltraSignupRaceResult> Results { get; set; } = new();
    }

    /// <summary>
    /// Represents a computed Personal Record (PR) summary row for a single standard distance or fixed-time category.
    /// </summary>
    internal sealed class UltraSignupPrRecord {

        /// <summary>
        /// Gets the standardized distance or timed-event category label.
        /// </summary>
        public string Category { get; init; } = string.Empty;

        /// <summary>
        /// Gets the canonical distance in miles used to order PR categories logically.
        /// </summary>
        public double SortMiles {
            get; init;
        }

        /// <summary>
        /// Gets the total number of finishes recorded in this category.
        /// </summary>
        public int FinishCount {
            get; init;
        }

        /// <summary>
        /// Gets the winning PR race result entry.
        /// </summary>
        public required UltraSignupRaceResult BestRace {
            get; init;
        }
    }

    /// <summary>
    /// Communicates with UltraSignup participant pages, parses HTML race tables, computes PRs,
    /// and manages local JSON persistence in <c>%AppData%\SpartanMetrics\ultrasignup_prs.json</c>.
    /// </summary>
    internal static class UltraSignupClient {
        private static readonly string UltraHost = string.Join(".", "ultrasignup", "com");
        private static readonly string BaseUrl = $"https://{UltraHost}";

        private static readonly string AppDataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics");

        private static readonly string CachePath = Path.Combine(AppDataDir, "ultrasignup_prs.json");

        /// <summary>
        /// Builds the public UltraSignup participant search URL for the specified first and last name.
        /// </summary>
        /// <param name="firstName">Runner's first name.</param>
        /// <param name="lastName">Runner's last name.</param>
        /// <returns>The full UltraSignup participant results URL.</returns>
        public static string BuildParticipantSearchUrl(string firstName, string lastName) {
            string fname = Uri.EscapeDataString(firstName.Trim());
            string lname = Uri.EscapeDataString(lastName.Trim());
            return $"{BaseUrl}/results_participant.aspx?fname={fname}&lname={lname}";
        }

        /// <summary>
        /// Loads cached UltraSignup results and runner preferences from local application data.
        /// </summary>
        /// <returns>A populated <see cref="UltraSignupCacheStore"/> instance.</returns>
        public static UltraSignupCacheStore LoadCache() {
            try {
                if(File.Exists(CachePath)) {
                    string json = File.ReadAllText(CachePath);
                    return JsonSerializer.Deserialize<UltraSignupCacheStore>(json) ?? new UltraSignupCacheStore();
                }
            }
            catch {
            }
            return new UltraSignupCacheStore();
        }

        /// <summary>
        /// Saves UltraSignup results and runner preferences to local application data.
        /// </summary>
        /// <param name="store">The <see cref="UltraSignupCacheStore"/> to persist.</param>
        public static void SaveCache(UltraSignupCacheStore store) {
            try {
                Directory.CreateDirectory(AppDataDir);
                string json = JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(CachePath, json);
            }
            catch {
            }
        }

        /// <summary>
        /// Fetches and parses official race results directly from UltraSignup's public participant page
        /// using the runner's first and last name.
        /// </summary>
        /// <param name="firstName">Runner's first name.</param>
        /// <param name="lastName">Runner's last name.</param>
        /// <param name="token">Cancellation token used to abort the HTTP request.</param>
        /// <returns>A List of WorkoutSummary of parsed <see cref="UltraSignupRaceResult"/> entries.</returns>
        public static async Task<List<UltraSignupRaceResult>> FetchResultsByNameAsync(
            string firstName,
            string lastName,
            CancellationToken token = default) {
            if(string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
                throw new ArgumentException("Both first name and last name are required.");

            using var handler = new HttpClientHandler {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
            using var http = new HttpClient(handler);
            http.Timeout = TimeSpan.FromSeconds(25);
            http.DefaultRequestHeaders.TryAddWithoutValidation(
                "User-Agent",
                "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36");
            http.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");

            string url = BuildParticipantSearchUrl(firstName, lastName);
            using var response = await http.GetAsync(url, token);
            response.EnsureSuccessStatusCode();

            string html = await response.Content.ReadAsStringAsync(token);
            string fallbackProfile = $"{firstName.Trim()} {lastName.Trim()}";
            return ParseParticipantHtml(html, fallbackProfile);
        }

        /// <summary>
        /// Parses raw HTML from an UltraSignup participant or runner history page into structured
        /// UltraSignupRaceResult items.
        /// The HTML markup retrieved via HTTP or WebView2 DOM capture.
        /// Fallback runner profile name when no group header precedes a table.
        /// A List of WorkoutSummary of normalized UltraSignupRaceResult records.
        /// </summary>
        public static List<UltraSignupRaceResult> ParseParticipantHtml(string html, string defaultProfile) {
            var results = new List<UltraSignupRaceResult>();

            if(string.IsNullOrWhiteSpace(html))
                return results;

            string currentProfile = string.IsNullOrWhiteSpace(defaultProfile) ? "Runner" : defaultProfile.Trim();

            // Match runner group headings and table rows in document order
            var tokenRegex = new Regex(
                @"<(?<tag>h1|h2|h3|h4|div|span|tr)\b[^>]*>(?<inner>.*?)</\k<tag>>",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);
            var cellRegex = new Regex(
                @"<td\b[^>]*>(?<inner>.*?)</td>",
                RegexOptions.IgnoreCase | RegexOptions.Singleline);

            foreach(Match m in tokenRegex.Matches(html)) {
                string tag = m.Groups["tag"].Value.ToLowerInvariant();
                string inner = m.Groups["inner"].Value;

                if(tag != "tr") {
                    string plain = CleanHtmlText(inner);

                    if(plain.Length is > 5 and < 110 &&
                        Regex.IsMatch(plain, @"\b[MF]\d{1,3}\b", RegexOptions.IgnoreCase) &&
                        plain.Contains('-')) {
                        currentProfile = plain;
                    }
                    continue;
                }
                var cellMatches = cellRegex.Matches(inner);

                if(cellMatches.Count < 4)
                    continue;
                var cells = cellMatches
                .Select(c => CleanHtmlText(c.Groups["inner"].Value))
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .ToList();

                if(cells.Count < 4)
                    continue;
                int dateIdx = cells.FindIndex(c =>
                    DateTime.TryParse(c, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt) &&
                    dt.Year >= 1980 && dt.Year <= 2100);

                if(dateIdx < 0)
                    continue;
                DateTime.TryParse(cells[dateIdx], CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime raceDate);
                int timeIdx = -1;
                TimeSpan finishTime = TimeSpan.Zero;

                for(int i = dateIdx + 1; i < cells.Count; i++) {
                    if(TryParseUltraDuration(cells[i], out TimeSpan parsedDur)) {
                        timeIdx = i;
                        finishTime = parsedDur;
                        break;
                    }
                }

                if(timeIdx < 0 || finishTime <= TimeSpan.Zero)
                    continue;
                string eventName = dateIdx + 1 < timeIdx
                ? cells[dateIdx + 1]
                : dateIdx > 0 ? cells[dateIdx - 1] : "UltraSignup Event";
                string rawDistance = string.Empty;

                for(int i = dateIdx + 1; i < cells.Count; i++) {
                    if(i == timeIdx)
                        continue;

                    if(LooksLikeDistanceOrTimedLabel(cells[i])) {
                        rawDistance = cells[i];
                        break;
                    }
                }

                if(string.IsNullOrWhiteSpace(rawDistance))
                    rawDistance = ExtractDistanceFromEventName(eventName);
                var (category, miles, isFixedTime) = NormalizeDistanceCategory(rawDistance, eventName);
                double rankPct = 0;
                string overallPlace = string.Empty;

                for(int i = timeIdx + 1; i < cells.Count; i++) {
                    string token = cells[i];

                    if(token.EndsWith("%") && double.TryParse(token.TrimEnd('%'), NumberStyles.Any, CultureInfo.InvariantCulture, out double pct))
                        rankPct = pct;
                    else if(string.IsNullOrEmpty(overallPlace) && Regex.IsMatch(token, @"^\d+(\s*/\s*\d+)?$"))
                        overallPlace = token;
                }
                results.Add(new UltraSignupRaceResult {
                    RunnerProfile = currentProfile,
                    EventName = eventName,
                    RaceDate = raceDate.Date,
                    RawDistance = string.IsNullOrWhiteSpace(rawDistance) ? category : rawDistance,
                    DistanceCategory = category,
                    DistanceMiles = Math.Round(miles, 2),
                    IsFixedTimeEvent = isFixedTime,
                    FinishTime = finishTime,
                    FormattedFinishTime = FormatDuration(finishTime),
                    OverallPlace = overallPlace,
                    RankPercent = rankPct
                });
            }

            return results
            .GroupBy(r => $"{r.RunnerProfile}|{r.EventName}|{r.RaceDate:yyyy-MM-dd}|{r.FormattedFinishTime}")
            .Select(g => g.First())
            .OrderByDescending(r => r.RaceDate)
            .ToList();
        }

        /// <summary>
        /// Parses rendered UltraSignup page text (from WebView2 <c>innerText</c> across main document and iframes)
        /// into structured <see cref="UltraSignupRaceResult"/> records, handling both standard finish times and
        /// fixed-time mileage results.
        /// </summary>
        /// <param name="pageText">The combined plain text extracted from the rendered UltraSignup page.</param>
        /// <param name="defaultProfile">Fallback runner profile name when no profile banner is detected.</param>
        /// <returns>A deduplicated List of WorkoutSummary of <see cref="UltraSignupRaceResult"/> records sorted newest first.</returns>
        public static List<UltraSignupRaceResult> ParseRenderedPageText(string pageText, string defaultProfile) {
            var results = new List<UltraSignupRaceResult>();

            if(string.IsNullOrWhiteSpace(pageText))
                return results;

            // Split rendered page text on newlines AND tabs so table cells and flex columns become clean tokens
            List<string> lines = pageText
            .Split(new[] { "\r\n", "\r", "\n", "\t" }, StringSplitOptions.RemoveEmptyEntries)
            .Select(l => Regex.Replace(l, @"\s+", " ").Trim())
            .Where(l => !string.IsNullOrWhiteSpace(l))
            .ToList();

            string currentProfile = string.IsNullOrWhiteSpace(defaultProfile) ? "Runner" : defaultProfile.Trim();

            // Detect runner header such as "Christina Austin F56"
            for(int i = 0; i < lines.Count; i++) {
                Match profMatch = Regex.Match(lines[i], @"^([A-Za-z][A-Za-z\s\.\-']+?)\s+([MF]\d{1,3})$");

                if(profMatch.Success) {
                    currentProfile = $"{profMatch.Groups[1].Value.Trim()} ({profMatch.Groups[2].Value.ToUpperInvariant()})";
                    break;
                }
            }

            // Walk tokens looking for race date tokens (e.g., "Sep 27, 2026" or "Nov 20, 2026")
            for(int i = 0; i < lines.Count; i++) {
                if(!TryParseUltraDateLine(lines[i], out DateTime raceDate))
                    continue;

                // Look backward up to 5 tokens for the event title (skipping metadata lines)
                string eventLine = string.Empty;
                string overallPlace = string.Empty;

                for(int back = 1; back <= 5 && i - back >= 0; back++) {
                    string candidate = lines[i - back];

                    if(TryParseUltraDateLine(candidate, out _))
                        break;

                    if(candidate.StartsWith("Overall:", StringComparison.OrdinalIgnoreCase)) {
                        Match ovMatch = Regex.Match(candidate, @"Overall:\s*(\d+)", RegexOptions.IgnoreCase);

                        if(ovMatch.Success)
                            overallPlace = ovMatch.Groups[1].Value;
                        continue;
                    }

                    if(candidate.StartsWith("Age:", StringComparison.OrdinalIgnoreCase) ||
                        candidate.StartsWith("Rank:", StringComparison.OrdinalIgnoreCase) ||
                        candidate.StartsWith("DP:", StringComparison.OrdinalIgnoreCase) ||
                        candidate.Contains("Trophies", StringComparison.OrdinalIgnoreCase) ||
                        candidate.Contains("Races", StringComparison.OrdinalIgnoreCase) ||
                        candidate.Equals("Photos", StringComparison.OrdinalIgnoreCase)) {
                        continue;
                    }

                    eventLine = candidate;
                    break;
                }

                if(string.IsNullOrWhiteSpace(eventLine))
                    continue;

                // Extract event name and distance from "Event Name - Distance - City, ST"
                string rawDistance = ExtractDistanceFromEventName(eventLine);
                var (category, miles, isFixedTime) = NormalizeDistanceCategory(rawDistance, eventLine);

                // Look forward up to 6 tokens after the date for Finish Time, Fixed-Time Miles, Overall Place, and Rank %
                TimeSpan finishTime = TimeSpan.Zero;
                double fixedTimeMiles = 0;
                double rankPct = 0;

                for(int fwd = 1; fwd <= 6 && i + fwd < lines.Count; fwd++) {
                    string nextLine = lines[i + fwd];

                    // Stop when we reach the next race date
                    if(TryParseUltraDateLine(nextLine, out _))
                        break;

                    if(nextLine.StartsWith("Overall:", StringComparison.OrdinalIgnoreCase)) {
                        Match ovMatch = Regex.Match(nextLine, @"Overall:\s*(\d+)", RegexOptions.IgnoreCase);

                        if(ovMatch.Success && string.IsNullOrEmpty(overallPlace))
                            overallPlace = ovMatch.Groups[1].Value;
                    }
                    else if(nextLine.StartsWith("Rank:", StringComparison.OrdinalIgnoreCase)) {
                        Match rkMatch = Regex.Match(nextLine, @"([\d\.]+)\s*%");

                        if(rkMatch.Success && double.TryParse(rkMatch.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double rk))
                            rankPct = rk;
                    }
                    else if(TimeSpan.TryParse(nextLine, out TimeSpan parsedDur))
                        finishTime = parsedDur;
                    else if(double.TryParse(nextLine, NumberStyles.Any, CultureInfo.InvariantCulture, out double distVal) && distVal > 0)
                        fixedTimeMiles = distVal;
                }

                // Handle fixed-time events (e.g., "Fat Ox - 6hrs" with 32.61 miles logged instead of HH:MM:SS)
                if(isFixedTime && fixedTimeMiles > 0) {
                    miles = fixedTimeMiles;

                    if(finishTime <= TimeSpan.Zero) {
                        Match hrMatch = Regex.Match(category, @"^(\d+)\s*Hour", RegexOptions.IgnoreCase);

                        if(hrMatch.Success && int.TryParse(hrMatch.Groups[1].Value, out int hrs))
                            finishTime = TimeSpan.FromHours(hrs);
                    }
                }

                // Skip upcoming races that have no finish time or distance recorded yet (e.g., Dec 28, 2026)
                if(finishTime <= TimeSpan.Zero)
                    continue;

                results.Add(new UltraSignupRaceResult {
                    RunnerProfile = currentProfile,
                    EventName = eventLine,
                    RaceDate = raceDate.Date,
                    RawDistance = string.IsNullOrWhiteSpace(rawDistance) ? category : rawDistance,
                    DistanceCategory = category,
                    DistanceMiles = Math.Round(miles, 2),
                    IsFixedTimeEvent = isFixedTime,
                    FinishTime = finishTime,
                    FormattedFinishTime = FormatDuration(finishTime),
                    OverallPlace = overallPlace,
                    RankPercent = rankPct
                });
            }

            return results
            .GroupBy(r => $"{r.RunnerProfile}|{r.EventName}|{r.RaceDate:yyyy-MM-dd}|{r.FormattedFinishTime}")
            .Select(g => g.First())
            .OrderByDescending(r => r.RaceDate)
            .ToList();
        }

        /// <summary>
        /// Parses UltraSignup date tokens such as <c>"Sep 27, 2026"</c>, <c>"Nov 20, 2026"</c>, or <c>"11/20/2026"</c>.
        /// </summary>
        /// <param name="text">The raw date token extracted from the rendered UltraSignup page.</param>
        /// <param name="date">Receives the parsed calendar <see cref="DateTime"/> when successful; otherwise <see cref="DateTime.MinValue"/>.</param>
        /// <returns><see langword="true"/> if &lt;paramref name="text"/> matched a valid UltraSignup date format; otherwise, <see langword="false"/>.</returns>
        private static bool TryParseUltraDateLine(string text, out DateTime date) {
            date = DateTime.MinValue;
            string clean = Regex.Replace(text.Trim(), @"\s+", " ");

            if(clean.Length is < 6 or > 26)
                return false;

            string[] formats = { "MMM d, yyyy", "MMM dd, yyyy", "MMMM d, yyyy", "MMMM dd, yyyy", "M/d/yyyy", "MM/dd/yyyy", "yyyy-MM-dd" };

            if(DateTime.TryParseExact(clean, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime exact)) {
                date = exact.Date;
                return date.Year >= 1980 && date.Year <= 2100;
            }

            return false;
        }

        /// <summary>
        /// Computes Personal Records across each distinct distance or fixed-time category from the supplied race results.
        /// </summary>
        public static List<UltraSignupPrRecord> ComputePersonalRecords(IEnumerable<UltraSignupRaceResult> results) {
            var valid = results.Where(r => r.FinishTime > TimeSpan.Zero).ToList();
            var prList = new List<UltraSignupPrRecord>();

            foreach(var grp in valid.GroupBy(r => r.DistanceCategory)) {
                bool isFixed = grp.Any(r => r.IsFixedTimeEvent);
                UltraSignupRaceResult best = isFixed
                ? grp.OrderByDescending(r => r.DistanceMiles).ThenBy(r => r.FinishTime).First()
                : grp.OrderBy(r => r.FinishTime).First();
                double sortMiles = grp.Max(r => r.DistanceMiles);

                if(sortMiles <= 0)
                    sortMiles = EstimateSortMilesFromCategory(grp.Key);
                prList.Add(new UltraSignupPrRecord {
                    Category = grp.Key,
                    SortMiles = sortMiles,
                    FinishCount = grp.Count(),
                    BestRace = best
                });
            }

            return prList
            .OrderBy(p => p.SortMiles)
            .ThenBy(p => p.Category)
            .ToList();
        }

        /// <summary>
        /// Normalizes a raw UltraSignup distance string or event title into a canonical PR bucket,
        /// distance in miles, and fixed-time indicator.
        /// </summary>
        public static (string Category, double Miles, bool IsFixedTime) NormalizeDistanceCategory(string rawDistance, string eventName) {
            string combined = $"{rawDistance} {eventName}".ToLowerInvariant();

            if(combined.Contains("spartathlon") || combined.Contains("246k") || combined.Contains("246 km"))
                return ("Spartathlon (246K)", 152.86, false);

            Match hourMatch = Regex.Match(rawDistance, @"\b(\d+)\s*(h|hr|hrs|hour|hours)\b", RegexOptions.IgnoreCase);

            if(hourMatch.Success && int.TryParse(hourMatch.Groups[1].Value, out int hours)) {
                double parsedMiles = ExtractNumericMiles(rawDistance);
                return ($"{hours} Hour", parsedMiles, true);
            }

            Match dayMatch = Regex.Match(rawDistance, @"\b(\d+)\s*(d|day|days)\b", RegexOptions.IgnoreCase);

            if(dayMatch.Success && int.TryParse(dayMatch.Groups[1].Value, out int days)) {
                double parsedMiles = ExtractNumericMiles(rawDistance);
                return ($"{days} Day", parsedMiles, true);
            }

            if(Regex.IsMatch(combined, @"\b100\s*(m|mi|mile|miles)\b") || combined.Contains("100 miler"))
                return ("100 Mile", 100.0, false);

            if(Regex.IsMatch(combined, @"\b100\s*(k|km)\b"))
                return ("100K", 62.14, false);

            if(Regex.IsMatch(combined, @"\b50\s*(m|mi|mile|miles)\b") || combined.Contains("50 miler"))
                return ("50 Mile", 50.0, false);

            if(Regex.IsMatch(combined, @"\b50\s*(k|km)\b"))
                return ("50K", 31.07, false);

            if(combined.Contains("half marathon") || combined.Contains("13.1"))
                return ("Half Marathon", 13.11, false);

            if(combined.Contains("marathon") || combined.Contains("26.2"))
                return ("Marathon", 26.22, false);

            if(Regex.IsMatch(combined, @"\b10\s*(k|km)\b"))
                return ("10K", 6.21, false);

            if(Regex.IsMatch(combined, @"\b5\s*(k|km)\b"))
                return ("5K", 3.11, false);

            Match kmMatch = Regex.Match(rawDistance, @"(\d+(.\d+)?)\s*(k|km)\b", RegexOptions.IgnoreCase);

            if(kmMatch.Success && double.TryParse(kmMatch.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double kmVal))
                return ($"{kmVal:0.#}K", kmVal * 0.621371, false);

            Match miMatch = Regex.Match(rawDistance, @"(\d+(.\d+)?)\s*(m|mi|mile|miles)\b", RegexOptions.IgnoreCase);

            if(miMatch.Success && double.TryParse(miMatch.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double miVal))
                return ($"{miVal:0.#} Mile", miVal, false);

            string clean = string.IsNullOrWhiteSpace(rawDistance) ? "Other Ultra" : rawDistance.Trim();
            return (clean, 0, false);
        }

        /// <summary>
        /// Executes the ExtractNumericMiles operation.
        /// </summary>
        /// <param name="text">The text parameter.</param>
        /// <returns>The result of ExtractNumericMiles.</returns>
        private static double ExtractNumericMiles(string text) {
            Match mi = Regex.Match(text, @"(\d+(.\d+)?)\s*(mi|mile|miles)\b", RegexOptions.IgnoreCase);

            if(mi.Success && double.TryParse(mi.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double miVal))
                return miVal;

            Match km = Regex.Match(text, @"(\d+(.\d+)?)\s*(k|km)\b", RegexOptions.IgnoreCase);

            if(km.Success && double.TryParse(km.Groups[1].Value, NumberStyles.Any, CultureInfo.InvariantCulture, out double kmVal))
                return kmVal * 0.621371;

            return 0;
        }

        /// <summary>
        /// Executes the EstimateSortMilesFromCategory operation.
        /// </summary>
        /// <param name="category">The category parameter.</param>
        /// <returns>The result of EstimateSortMilesFromCategory.</returns>
        private static double EstimateSortMilesFromCategory(string category) {
            Match hr = Regex.Match(category, @"^(\d+)\s*Hour", RegexOptions.IgnoreCase);

            if(hr.Success && int.TryParse(hr.Groups[1].Value, out int h))
                return 200.0 + h;

            Match day = Regex.Match(category, @"^(\d+)\s*Day", RegexOptions.IgnoreCase);

            if(day.Success && int.TryParse(day.Groups[1].Value, out int d))
                return 300.0 + (d * 24);

            return 999.0;
        }

        /// <summary>
        /// Executes the LooksLikeDistanceOrTimedLabel operation.
        /// </summary>
        /// <param name="text">The text parameter.</param>
        /// <returns>The result of LooksLikeDistanceOrTimedLabel.</returns>
        private static bool LooksLikeDistanceOrTimedLabel(string text) =>
        Regex.IsMatch(text, @"\b(\d+(.\d+)?\s*(k|km|m|mi|mile|miles|h|hr|hrs|hour|hours|d|day|days)|marathon|half marathon|spartathlon)\b", RegexOptions.IgnoreCase);

        /// <summary>
        /// Executes the ExtractDistanceFromEventName operation.
        /// </summary>
        /// <param name="eventName">The eventName parameter.</param>
        /// <returns>The result of ExtractDistanceFromEventName.</returns>
        private static string ExtractDistanceFromEventName(string eventName) {
            Match m = Regex.Match(eventName, @"\b(\d+(.\d+)?\s*(k|km|mi|mile|miles|h|hr|hour|hours)|half marathon|marathon|spartathlon)\b", RegexOptions.IgnoreCase);
            return m.Success ? m.Value.Trim() : string.Empty;
        }

        /// <summary>
        /// Parses an UltraSignup finish duration string formatted as <c>H:MM:SS</c>, <c>HH:MM:SS</c>,
        /// or <c>D:HH:MM:SS</c> into a <see cref="TimeSpan"/>.
        /// </summary>
        /// <param name="text">The raw duration text token from the UltraSignup results List of WorkoutSummary.</param>
        /// <param name="duration">Receives the parsed <see cref="TimeSpan"/> when valid; otherwise <see cref="TimeSpan.Zero"/>.</param>
        /// <returns><see langword="true"/> if &lt;paramref name="text"/> is a valid positive finish duration; otherwise, <see langword="false"/>.</returns>
        private static bool TryParseUltraDuration(string text, out TimeSpan duration) {
            duration = TimeSpan.Zero;
            string clean = text.Trim();

            if(!clean.Contains(':'))
                return false;

            string[] parts = clean.Split(':');

            if(parts.Length == 3 &&
                int.TryParse(parts[0], out int h) &&
                int.TryParse(parts[1], out int m) &&
                double.TryParse(parts[2], NumberStyles.Any, CultureInfo.InvariantCulture, out double s)) {
                duration = TimeSpan.FromHours(h) + TimeSpan.FromMinutes(m) + TimeSpan.FromSeconds(s);

                return duration > TimeSpan.Zero;
            }

            if(parts.Length == 4 &&
                int.TryParse(parts[0], out int d) &&
                int.TryParse(parts[1], out int dh) &&
                int.TryParse(parts[2], out int dm) &&
                double.TryParse(parts[3], NumberStyles.Any, CultureInfo.InvariantCulture, out double ds)) {
                duration = TimeSpan.FromDays(d) + TimeSpan.FromHours(dh) + TimeSpan.FromMinutes(dm) + TimeSpan.FromSeconds(ds);

                return duration > TimeSpan.Zero;
            }

            return false;
        }

        /// <summary>
        /// Executes the FormatDuration operation.
        /// </summary>
        /// <param name="ts">The ts parameter.</param>
        /// <returns>The result of FormatDuration.</returns>
        private static string FormatDuration(TimeSpan ts) =>
        $"{(int)ts.TotalHours}:{ts.Minutes:D2}:{ts.Seconds:D2}";

        /// <summary>
        /// Executes the CleanHtmlText operation.
        /// </summary>
        /// <param name="htmlFragment">The htmlFragment parameter.</param>
        /// <returns>The result of CleanHtmlText.</returns>
        private static string CleanHtmlText(string htmlFragment) {
            string noTags = Regex.Replace(htmlFragment, "<.*?>", " ");
            string decoded = WebUtility.HtmlDecode(noTags);
            return Regex.Replace(decoded, @"\s+", " ").Trim();
        }
    }
}

