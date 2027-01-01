// ============================================================================
// File:        WorkoutHelper.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 20, 2026
// Description: Local JSON persistence and themed dialogs for subjective workout
//              logging (RPE, Weather, Nutrition, Race/Key Workout flags),
//              Shoe & Bike Gear mileage tracking with wear alerts, and
//              Multi-Sport Brick / Multi-Day Stage grouping analysis.
// ============================================================================
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Windows.Forms;
using WorkoutList = System.Collections.Generic.List<SpartanMetrics.WorkoutSummary>;

namespace SpartanMetrics {

    /// <summary>
    /// Stores user-entered subjective context, gear assignment, and race flags for a single workout.
    /// </summary>
    public sealed class WorkoutNoteEntry {

        /// <summary>
        /// Gets or sets the unique identifier key used to track and deduplicate the workout record.
        /// </summary>
        public string WorkoutKey { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the Rate of Perceived Exertion (RPE) score for the workout.
        /// </summary>
        public int Rpe {
            get; set;
        }

        /// <summary>
        /// Gets or sets the name of the gear or equipment (such as shoes or bike) used during the workout.
        /// </summary>
        public string GearName { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the weather conditions recorded during the workout.
        /// </summary>
        public string Weather { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the nutrition and hydration details logged for the workout.
        /// </summary>
        public string Nutrition { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets additional user notes or comments about the workout.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets a value indicating whether the workout was a race or key training session.
        /// </summary>
        public bool IsRaceOrKeyWorkout {
            get; set;
        }
    }

    /// <summary>
    /// Represents a piece of athletic equipment (running shoes, bike, etc.) and its wear threshold.
    /// </summary>
    public sealed class GearItem {

        /// <summary>
        /// Gets or sets the display name or model of the gear item.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the category of the gear item (for example, Running Shoes or Bike).
        /// </summary>
        public string Category { get; set; } = "Running Shoes";

        /// <summary>
        /// Gets or sets the mileage threshold at which a replacement alert is triggered.
        /// </summary>
        public double AlertMiles { get; set; } = 400.0;

        /// <summary>
        /// Gets or sets the starting mileage logged on the gear prior to tracking in the application.
        /// </summary>
        public double InitialMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the gear item has been retired from active use.
        /// </summary>
        public bool IsRetired {
            get; set;
        }
    }

    /// <summary>
    /// Root JSON container persisted to <c>%AppData%\SpartanMetrics\workout_notes.json</c>.
    /// </summary>
    public sealed class WorkoutDataStore {

        /// <summary>
        /// Gets or sets the dictionary mapping unique workout keys to their corresponding <see cref="WorkoutNoteEntry"/> metadata.
        /// </summary>
        public Dictionary<string, WorkoutNoteEntry> NotesByKey { get; set; } = new();

        /// <summary>
        /// Gets or sets the List of WorkoutSummary of tracked <see cref="GearItem"/> entries.
        /// </summary>
        public List<GearItem> GearList { get; set; } = new();

        /// <summary>
        /// Gets or sets the athlete's target weekly distance goal in miles (0 disables weekly goal tracking).
        /// </summary>
        public double WeeklyMileageGoal { get; set; } = 40.0;

        /// <summary>
        /// Gets or sets the athlete's target annual distance goal in miles (0 disables annual goal tracking).
        /// </summary>
        public double AnnualMileageGoal { get; set; } = 1500.0;

        /// <summary>
        /// Gets or sets the List of WorkoutSummary of upcoming target races for countdown and pace planning.
        /// </summary>
        public List<TargetRaceEntry> TargetRaces { get; set; } = new();

        /// <summary>
        /// Gets or sets personal errands, appointments, and chores.
        /// </summary>
        public List<CalendarItemEntry> CalendarItems { get; set; } = new();

        /// <summary>
        /// Gets or sets the athlete's target weekly cycling mileage goal in miles.
        /// </summary>
        public double WeeklyBikeGoal { get; set; } = 100.0;

        /// <summary>
        /// Gets or sets the athlete's target annual cycling mileage goal in miles.
        /// </summary>
        public double AnnualBikeGoal { get; set; } = 3000.0;

        /// <summary>
        /// Gets or sets the athlete's target weekly swimming mileage goal in miles.
        /// </summary>
        public double WeeklySwimGoal { get; set; } = 3.0;

        /// <summary>
        /// Gets or sets the athlete's target annual swimming mileage goal in miles.
        /// </summary>
        public double AnnualSwimGoal { get; set; } = 100.0;

        /// <summary>
        /// Gets or sets the weekly walking mileage goal.
        /// </summary>
        public double WeeklyWalkGoal {
            get; set;
        }

        /// <summary>
        /// Gets or sets the annual walking mileage goal.
        /// </summary>
        public double AnnualWalkGoal {
            get; set;
        }

        /// <summary>
        /// Gets or sets the weekly hiking mileage goal.
        /// </summary>
        public double WeeklyHikeGoal {
            get; set;
        }

        /// <summary>
        /// Gets or sets the annual hiking mileage goal.
        /// </summary>
        public double AnnualHikeGoal {
            get; set;
        }

        /// <summary>
        /// Gets or sets the list of active goal disciplines displayed in GoalsForm.
        /// </summary>
        public List<string> ActiveGoalDisciplines { get; set; } = new();
    }

    /// <summary>
    /// Represents a grouped Multi-Sport Brick session (same-day back-to-back) or Multi-Day Stage block.
    /// </summary>
    public sealed class GroupedWorkoutEvent {

        /// <summary>
        /// Gets the classification or grouping type for the combined workout (for example, Triathlon or Brick).
        /// </summary>
        public string GroupType { get; init; } = string.Empty;

        /// <summary>
        /// Gets the start date and time of the first segment in the group.
        /// </summary>
        public DateTime StartDate {
            get; init;
        }

        /// <summary>
        /// Gets the end date and time of the final segment in the group.
        /// </summary>
        public DateTime EndDate {
            get; init;
        }

        /// <summary>
        /// Gets a formatted summary of the sport disciplines included in the group.
        /// </summary>
        public string Disciplines { get; init; } = string.Empty;

        /// <summary>
        /// Gets the total number of individual workout segments in the group.
        /// </summary>
        public int SegmentCount {
            get; init;
        }

        /// <summary>
        /// Gets the cumulative distance in miles across all segments in the group.
        /// </summary>
        public double TotalMiles {
            get; init;
        }

        /// <summary>
        /// Gets the total active moving or elapsed workout duration across all segments.
        /// </summary>
        public TimeSpan ActiveTime {
            get; init;
        }

        /// <summary>
        /// Gets the total transition or rest gap duration between consecutive segments.
        /// </summary>
        public TimeSpan TransitionOrGapTime {
            get; init;
        }

        /// <summary>
        /// Gets the cumulative elevation gain in feet across all segments in the group.
        /// </summary>
        public int TotalAscentFeet {
            get; init;
        }

        /// <summary>
        /// Gets the collection of individual workout segments contained in the group.
        /// </summary>
        public WorkoutList Segments { get; init; } = new();
    }

    /// <summary>
    /// Represents an upcoming target race configured by the athlete for countdown and pace planning.
    /// </summary>
    public sealed class TargetRaceEntry {

        /// <summary>
        /// Gets or sets the display name of the target race (for example, <c>"Spartathlon"</c>).
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the calendar date of the race.
        /// </summary>
        public DateTime RaceDate { get; set; } = DateTime.Today.AddMonths(3);

        /// <summary>
        /// Gets or sets the race distance in miles.
        /// </summary>
        public double DistanceMiles { get; set; } = 26.2;

        /// <summary>
        /// Gets or sets the target finish duration in total seconds (0 if no time goal is set).
        /// </summary>
        public double GoalDurationSeconds {
            get; set;
        }

        /// <summary>
        /// Gets or sets the race discipline (for example, <c>"Running"</c>, <c>"Triathlon"</c>, <c>"Cycling"</c>, or <c>"Swimming"</c>).
        /// </summary>
        public string Sport { get; set; } = "Running";

        /// <summary>
        /// Gets or sets the swim leg distance in miles for triathlon events.
        /// </summary>
        public double SwimMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets the cycling leg distance in miles for triathlon events.
        /// </summary>
        public double BikeMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets the run leg distance in miles for triathlon events.
        /// </summary>
        public double RunMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets the second run leg distance in miles for duathlon events.
        /// </summary>
        public double Run2Miles {
            get; set;
        }

        /// <summary>
        /// Gets or sets the underlying discipline (e.g., <c>"Run"</c>, <c>"Bike"</c>, <c>"Mountain Bike"</c>, or <c>"Swim"</c>)
        /// when <see cref="Sport"/> is set to <c>"Fixed Time"</c>.
        /// </summary>
        public string FixedTimeDiscipline { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the race venue city, state, or address.
        /// </summary>
        public string Location { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the athlete's starting address for travel distance and directions.
        /// </summary>
        public string FromAddress { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the driving distance in miles from <see cref="FromAddress"/> to <see cref="Location"/>.
        /// </summary>
                public double DistanceFromMiles {
            get; set;
        }

        /// <summary>
        /// Gets or sets a value indicating whether the athlete has registered for this race.
        /// Once set to <see langword="true"/>, registration cannot be untoggled.
        /// </summary>
        public bool IsRegistered {
            get; set;
        }

        /// <summary>
        /// Gets or sets the official website URL for the race.
        /// </summary>
        public string WebsiteUrl { get; set; } = string.Empty;
    }

    /// <summary>
    /// Manages loading, saving, querying, and grouping subjective workout metadata and gear mileage.
    /// </summary>
    internal static class WorkoutHelper {
        private static readonly string NotesFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "SpartanMetrics",
            "workout_notes.json");

        /// <summary>
        /// Generates a stable key matching a workout across Garmin .FIT and Strava records.
        /// </summary>
        public static string BuildWorkoutKey(WorkoutSummary workout) {
            string sportToken = workout.Sport.Trim().ToLowerInvariant();
            return $"{workout.Date:yyyyMMdd_HHmm}_{sportToken}_{workout.DistanceMiles:F1}";
        }

        /// <summary>
        /// Loads saved workout notes and gear definitions from local application data.
        /// </summary>
        public static WorkoutDataStore Load() {
            try {
                if(File.Exists(NotesFilePath)) {
                    string json = File.ReadAllText(NotesFilePath);
                    return JsonSerializer.Deserialize<WorkoutDataStore>(json) ?? new WorkoutDataStore();
                }
            }
            catch {
            }
            return new WorkoutDataStore();
        }

        /// <summary>
        /// Persists all workout notes and gear definitions to local application data.
        /// </summary>
        public static void Save(WorkoutDataStore store) {
            if(store == null)
                return;

            string? dir = Path.GetDirectoryName(NotesFilePath);

            if(!string.IsNullOrEmpty(dir))
                Directory.CreateDirectory(dir);

            string json = JsonSerializer.Serialize(store, new JsonSerializerOptions { WriteIndented = true });
            string tmpPath = NotesFilePath + ".tmp";

            for(int attempt = 0; attempt < 3; attempt++) {
                try {
                    File.WriteAllText(tmpPath, json);
                    File.Copy(tmpPath, NotesFilePath, true);
                    File.Delete(tmpPath);
                    return;
                }
                catch {
                    System.Threading.Thread.Sleep(40);
                }
            }
        }

        /// <summary>
        /// Computes total lifetime distance logged on a specific gear item across all loaded workouts.
        /// </summary>
        public static double GetTotalGearMiles(WorkoutDataStore store, IEnumerable<WorkoutSummary> allWorkouts, GearItem gear) {
            double loggedMiles = allWorkouts
            .Where(w => {
                string key = BuildWorkoutKey(w);
                return store.NotesByKey.TryGetValue(key, out var entry)
                && string.Equals(entry.GearName, gear.Name, StringComparison.OrdinalIgnoreCase);
            })
            .Sum(w => w.DistanceMiles);

            return Math.Round(gear.InitialMiles + loggedMiles, 2);
        }

        /// <summary>
        /// Detects same-day Multi-Sport Brick workouts (transitions &lt;= 45 minutes) and Multi-Day Stage blocks
        /// (consecutive days flagged as Race / Key Workout).
        /// </summary>
        public static List<GroupedWorkoutEvent> DetectBricksAndStages(
            IEnumerable<WorkoutSummary> workouts,
            WorkoutDataStore store) {
            var ordered = workouts.OrderBy(w => w.Date).ToList();
            var results = new List<GroupedWorkoutEvent>();

            if(ordered.Count < 2)
                return results;

            var consumed = new HashSet<int>();

            // 1. Detect Same-Day Multi-Sport Bricks (workouts within 45 minutes of previous workout end)
            for(int i = 0; i < ordered.Count; i++) {
                if(consumed.Contains(i))
                    continue;

                var chain = new List<int> { i };

                for(int j = i + 1; j < ordered.Count; j++) {
                    if(consumed.Contains(j))
                        continue;

                    WorkoutSummary prev = ordered[chain.Last()];
                    WorkoutSummary next = ordered[j];

                    if(next.Date.Date != prev.Date.Date)
                        break;

                    DateTime prevEnd = prev.Date.Add(prev.Duration);
                    TimeSpan gap = next.Date - prevEnd;

                    if(gap.TotalMinutes >= -5 && gap.TotalMinutes <= 45)
                        chain.Add(j);
                }

                if(chain.Count >= 2) {
                    foreach(int idx in chain)
                        consumed.Add(idx);

                    var segs = chain.Select(idx => ordered[idx]).ToList();
                    TimeSpan active = TimeSpan.FromSeconds(segs.Sum(s => s.Duration.TotalSeconds));
                    TimeSpan totalSpan = (segs.Last().Date.Add(segs.Last().Duration)) - segs.First().Date;
                    TimeSpan transition = totalSpan > active ? totalSpan - active : TimeSpan.Zero;

                    results.Add(new GroupedWorkoutEvent {
                        GroupType = segs.Select(s => s.Sport).Distinct().Count() > 1 ? "Multi-Sport Brick" : "Double Session",
                        StartDate = segs.First().Date,
                        EndDate = segs.Last().Date.Add(segs.Last().Duration),
                        Disciplines = string.Join(" → ", segs.Select(s => s.Sport)),
                        SegmentCount = segs.Count,
                        TotalMiles = Math.Round(segs.Sum(s => s.DistanceMiles), 2),
                        ActiveTime = active,
                        TransitionOrGapTime = transition,
                        TotalAscentFeet = segs.Sum(s => s.TotalAscentFeet),
                        Segments = segs
                    });
                }
            }

            // 2. Detect Multi-Day Stage Blocks (consecutive calendar days flagged as Race / Key Workout)
            var flaggedWorkouts = ordered
            .Where(w => store.NotesByKey.TryGetValue(BuildWorkoutKey(w), out var note) && note.IsRaceOrKeyWorkout)
            .ToList();

            int fIdx = 0;

            while(fIdx < flaggedWorkouts.Count) {
                var stageChain = new WorkoutList { flaggedWorkouts[fIdx] };
                int nextIdx = fIdx + 1;

                while(nextIdx < flaggedWorkouts.Count) {
                    double dayDiff = (flaggedWorkouts[nextIdx].Date.Date - stageChain.Last().Date.Date).TotalDays;

                    if(dayDiff >= 0 && dayDiff <= 1) {
                        stageChain.Add(flaggedWorkouts[nextIdx]);
                        nextIdx++;
                    }
                    else
                        break;
                }

                if(stageChain.Select(s => s.Date.Date).Distinct().Count() >= 2) {
                    TimeSpan active = TimeSpan.FromSeconds(stageChain.Sum(s => s.Duration.TotalSeconds));
                    results.Add(new GroupedWorkoutEvent {
                        GroupType = "Multi-Day Stage Race",
                        StartDate = stageChain.First().Date,
                        EndDate = stageChain.Last().Date.Add(stageChain.Last().Duration),
                        Disciplines = $"{stageChain.Select(s => s.Date.Date).Distinct().Count()} Days ({string.Join(", ", stageChain.Select(s => s.Sport).Distinct())})",
                        SegmentCount = stageChain.Count,
                        TotalMiles = Math.Round(stageChain.Sum(s => s.DistanceMiles), 2),
                        ActiveTime = active,
                        TransitionOrGapTime = TimeSpan.Zero,
                        TotalAscentFeet = stageChain.Sum(s => s.TotalAscentFeet),
                        Segments = stageChain
                    });
                }
                fIdx = nextIdx;
            }

            return results.OrderByDescending(r => r.StartDate).ToList();
        }
    }

    /// <summary>
    /// Themed dialog for editing subjective workout notes, RPE (1-10), weather, nutrition, gear, and Race/Key flag.
    /// </summary>
    internal sealed class WorkoutNoteEditorForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);
        private readonly ComboBox cmbRpe = new();
        private readonly ComboBox cmbGear = new();
        private readonly TextBox txtWeather = new();
        private readonly TextBox txtNutrition = new();
        private readonly TextBox txtNotes = new();
        private readonly CheckBox chkRaceFlag = new();

        /// <summary>
        /// Gets or sets the ResultEntry property.
        /// </summary>
        public WorkoutNoteEntry ResultEntry {
            get;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkoutNoteEditorForm"/> dialog for editing
        /// subjective workout details, gear assignments, and race/key tags.
        /// </summary>
        /// <param name="workout">The <see cref="WorkoutSummary"/> being annotated.</param>
        /// <param name="existing">The existing <see cref="WorkoutNoteEntry"/> for the workout.</param>
        /// <param name="availableGear">The List of WorkoutSummary of configured <see cref="GearItem"/> entries.</param>
        /// <param name="appIcon">The application icon displayed in the dialog title bar.</param>
        /// <param name="theme">The active <see cref="AppTheme"/> palette.</param>
        /// <param name="darkMode"><see langword="true"/> if Dark Mode is enabled; otherwise, <see langword="false"/>.</param>
        public WorkoutNoteEditorForm(WorkoutSummary workout, WorkoutNoteEntry existing, IEnumerable<GearItem>
            availableGear, Icon? appIcon, AppTheme theme, bool darkMode) {
            ThemePalette palette = ThemePalette.Get(theme, darkMode);

            ResultEntry = new WorkoutNoteEntry {
                WorkoutKey = existing.WorkoutKey,
                Rpe = existing.Rpe,
                GearName = existing.GearName,
                Weather = existing.Weather,
                Nutrition = existing.Nutrition,
                Notes = existing.Notes,
                IsRaceOrKeyWorkout = existing.IsRaceOrKeyWorkout
            };

            Text = $"Workout Log & Notes — {workout.Sport} ({workout.Date:MM/dd/yyyy})";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(520, 445);
            Icon = appIcon;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            if(palette.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            var lblHeader = new Label {
                Text = $"{workout.Date:MM/dd/yyyy HH:mm}  •  {workout.Sport}  •  {workout.DistanceMiles:F2} mi  ({workout.FormattedDuration})",
                Font = new Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold),
                Location = new Point(20, 16),
                Size = new Size(480, 24),
                ForeColor = (theme == AppTheme.AekAthens && !darkMode) || (theme == AppTheme.Spartathlon && darkMode)
                ? palette.TextFg
                : palette.PrimaryAccent
            };

            var lblRpe = new Label { Text = "RPE (1–10):", Location = new Point(20, 54), AutoSize = true };
            cmbRpe.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRpe.Location = new Point(130, 50);
            cmbRpe.Size = new Size(150, 26);
            cmbRpe.BackColor = palette.ControlBg;
            cmbRpe.ForeColor = palette.TextFg;

            cmbRpe.Items.AddRange(new object[] {
                    "0 - Not Rated",
                    "1 - Very Light",
                    "2 - Easy Recovery",
                    "3 - Moderate Base",
                    "4 - Somewhat Hard",
                    "5 - Steady Aerobic",
                    "6 - Tempo Effort",
                    "7 - Threshold / Hard",
                    "8 - Very Hard",
                    "9 - Near Maximal",
                    "10 - All-Out Race"
            });

            cmbRpe.SelectedIndex = Math.Clamp(existing.Rpe, 0, 10);
            chkRaceFlag.Text = "★ Race / Key Workout";
            chkRaceFlag.Font = new Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            chkRaceFlag.Location = new Point(305, 52);
            chkRaceFlag.AutoSize = true;
            chkRaceFlag.Checked = existing.IsRaceOrKeyWorkout;

            var lblGear = new Label { Text = "Shoes / Gear:", Location = new Point(20, 92), AutoSize = true };

            cmbGear.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGear.Location = new Point(130, 88);
            cmbGear.Size = new Size(365, 26);
            cmbGear.BackColor = palette.ControlBg;
            cmbGear.ForeColor = palette.TextFg;
            cmbGear.Items.Add("(None)");

            foreach(var g in availableGear.Where(g => !g.IsRetired))
                cmbGear.Items.Add(g.Name);

            int gearIdx = cmbGear.Items.IndexOf(existing.GearName);

            cmbGear.SelectedIndex = gearIdx >= 0 ? gearIdx : 0;

            var lblWeather = new Label { Text = "Weather / Heat:", Location = new Point(20, 130), AutoSize = true };

            txtWeather.Location = new Point(130, 126);
            txtWeather.Size = new Size(365, 26);
            txtWeather.BackColor = palette.ControlBg;
            txtWeather.ForeColor = palette.TextFg;
            txtWeather.PlaceholderText = "e.g., 78°F sunny, light wind, 40% humidity";
            txtWeather.Text = existing.Weather;

            var lblNutrition = new Label { Text = "Nutrition / Fuel:", Location = new Point(20, 168), AutoSize = true };

            txtNutrition.Location = new Point(130, 164);
            txtNutrition.Size = new Size(365, 26);
            txtNutrition.BackColor = palette.ControlBg;
            txtNutrition.ForeColor = palette.TextFg;
            txtNutrition.PlaceholderText = "e.g., 2 gels, 24 oz electrolytes, 250 kcal/hr";
            txtNutrition.Text = existing.Nutrition;

            var lblNotes = new Label { Text = "Session Notes:", Location = new Point(20, 206), AutoSize = true };

            txtNotes.Location = new Point(130, 202);
            txtNotes.Size = new Size(365, 175);
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.BackColor = palette.ControlBg;
            txtNotes.ForeColor = palette.TextFg;
            txtNotes.Text = existing.Notes;

            var btnSave = new Button {
                Text = "Save Log",
                DialogResult = DialogResult.OK,
                Location = new Point(295, 395),
                Size = new Size(96, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.SecondaryAccent,
                ForeColor = Color.White
            };

            btnSave.Click += (s, e) => {
                ResultEntry.Rpe = cmbRpe.SelectedIndex;
                ResultEntry.GearName = cmbGear.SelectedIndex > 0 ? cmbGear.SelectedItem?.ToString() ?? string.Empty : string.Empty;
                ResultEntry.Weather = txtWeather.Text.Trim();
                ResultEntry.Nutrition = txtNutrition.Text.Trim();
                ResultEntry.Notes = txtNotes.Text.Trim();
                ResultEntry.IsRaceOrKeyWorkout = chkRaceFlag.Checked;
            };

            var btnCancel = new Button {
                Text = "Cancel",
                DialogResult = DialogResult.Cancel,
                Location = new Point(399, 395),
                Size = new Size(96, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            };

            AcceptButton = btnSave;
            CancelButton = btnCancel;

            Controls.AddRange(new Control[] {lblHeader, lblRpe, cmbRpe, chkRaceFlag, lblGear, cmbGear, lblWeather,
                    txtWeather, lblNutrition, txtNutrition, lblNotes, txtNotes, btnSave, btnCancel});
            FormHelpDialog.ApplyToForm(this);
        }
    }

    /// <summary>
    /// Themed modal dialog for adding, editing, retiring, and removing running shoes, bikes, and wear alert thresholds.
    /// </summary>
    internal sealed class GearTrackerForm : Form {
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        private readonly WorkoutDataStore store;
        private readonly WorkoutList allWorkouts;
        private readonly DataGridView dgvGear = new();
        private readonly TextBox txtGearName = new();
        private readonly ComboBox cmbCategory = new();
        private readonly NumericUpDown numAlertMiles = new();
        private readonly NumericUpDown numInitialMiles = new();
        private readonly CheckBox chkRetired = new();
        private readonly Button btnAdd = new();
        private readonly Button btnUpdate = new();
        private string? editingOriginalName;

        /// <summary>
        /// Initializes a new instance of the <see cref="GearTrackerForm"/> class.
        /// </summary>
        public GearTrackerForm(
            WorkoutDataStore store,
            WorkoutList allWorkouts,
            Icon? appIcon,
            AppTheme theme,
            bool darkMode) {
            this.store = store;
            this.allWorkouts = allWorkouts;
            ThemePalette palette = ThemePalette.Get(theme, darkMode);

            Text = "Shoe & Bike Gear Mileage Tracker";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(740, 490);
            Icon = appIcon;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            if(palette.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            dgvGear.Location = new Point(18, 18);
            dgvGear.Size = new Size(704, 275);
            dgvGear.ReadOnly = true;
            dgvGear.AllowUserToAddRows = false;
            dgvGear.RowHeadersVisible = false;
            dgvGear.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGear.MultiSelect = false;
            dgvGear.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvGear.BackgroundColor = palette.CardBg;
            dgvGear.DefaultCellStyle.BackColor = palette.CardBg;
            dgvGear.DefaultCellStyle.ForeColor = palette.TextFg;
            dgvGear.EnableHeadersVisualStyles = false;
            dgvGear.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            dgvGear.ColumnHeadersDefaultCellStyle.ForeColor = palette.HeaderBg.GetBrightness() > 0.6f ? Color.Black : Color.White;

            dgvGear.Columns.Add("colName", "Gear Name");
            dgvGear.Columns.Add("colCat", "Category");
            dgvGear.Columns.Add("colPrior", "Prior Miles");
            dgvGear.Columns.Add("colMiles", "Total Miles");
            dgvGear.Columns.Add("colLimit", "Alert Limit");
            dgvGear.Columns.Add("colStatus", "Wear Status");

            dgvGear.SelectionChanged += (s, e) => LoadSelectedGearIntoEditor();
            dgvGear.CellDoubleClick += (s, e) => LoadSelectedGearIntoEditor();

            var lblName = new Label { Text = "Gear Name:", Location = new Point(18, 308), AutoSize = true };
            txtGearName.Location = new Point(18, 328);
            txtGearName.Size = new Size(230, 26);
            txtGearName.BackColor = palette.ControlBg;
            txtGearName.ForeColor = palette.TextFg;
            txtGearName.PlaceholderText = "e.g., Hoka Clifton 9 #2";

            var lblCat = new Label { Text = "Category:", Location = new Point(258, 308), AutoSize = true };
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Location = new Point(258, 328);
            cmbCategory.Size = new Size(145, 26);
            cmbCategory.BackColor = palette.ControlBg;
            cmbCategory.ForeColor = palette.TextFg;
            cmbCategory.Items.AddRange(new object[] { "Running Shoes", "Trail Shoes", "Road / Tri Bike", "Trainer / Other" });
            cmbCategory.SelectedIndex = 0;

            var lblInit = new Label { Text = "Prior Miles:", Location = new Point(413, 308), AutoSize = true };
            numInitialMiles.Location = new Point(413, 328);
            numInitialMiles.Size = new Size(85, 26);
            numInitialMiles.DecimalPlaces = 1;
            numInitialMiles.Maximum = 25000;
            numInitialMiles.BackColor = palette.ControlBg;
            numInitialMiles.ForeColor = palette.TextFg;

            var lblAlert = new Label { Text = "Alert At (mi):", Location = new Point(508, 308), AutoSize = true };
            numAlertMiles.Location = new Point(508, 328);
            numAlertMiles.Size = new Size(85, 26);
            numAlertMiles.Maximum = 25000;
            numAlertMiles.Value = 400;
            numAlertMiles.BackColor = palette.ControlBg;
            numAlertMiles.ForeColor = palette.TextFg;

            chkRetired.Text = "Retired (hide from active dropdown)";
            chkRetired.Location = new Point(18, 366);
            chkRetired.AutoSize = true;

            btnAdd.Text = "Add New";
            btnAdd.Location = new Point(605, 326);
            btnAdd.Size = new Size(117, 28);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.BackColor = palette.SecondaryAccent;
            btnAdd.ForeColor = Color.White;
            btnAdd.Click += (s, e) => AddGearItem();

            btnUpdate.Text = "Update Selected";
            btnUpdate.Location = new Point(605, 362);
            btnUpdate.Size = new Size(117, 28);
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.BackColor = palette.PrimaryAccent;
            btnUpdate.ForeColor = (theme == AppTheme.AekAthens && darkMode) || (theme == AppTheme.Spartathlon && darkMode)
            ? Color.FromArgb(18, 18, 18)
            : Color.White;
            btnUpdate.Enabled = false;
            btnUpdate.Click += (s, e) => UpdateSelectedGearItem();

            var btnClearForm = new Button {
                Text = "Clear Form",
                Location = new Point(495, 362),
                Size = new Size(100, 28),
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            };
            btnClearForm.Click += (s, e) => ClearEditorInputs();

            var btnDelete = new Button {
                Text = "Remove Selected",
                Location = new Point(18, 432),
                Size = new Size(135, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.ControlBg,
                ForeColor = palette.TextFg
            };
            btnDelete.Click += (s, e) => {
                if(dgvGear.CurrentRow == null || dgvGear.CurrentRow.Index < 0)
                    return;

                string? selectedName = dgvGear.CurrentRow.Cells[0].Value?.ToString();
                store.GearList.RemoveAll(g => g.Name == selectedName);
                WorkoutHelper.Save(store);
                ClearEditorInputs();
                RefreshGearGrid();
            };

            var btnClose = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Location = new Point(626, 432),
                Size = new Size(96, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.SecondaryAccent,
                ForeColor = Color.White
            };

            Controls.AddRange(new Control[] {
                    dgvGear, lblName, txtGearName, lblCat, cmbCategory,
                    lblInit, numInitialMiles, lblAlert, numAlertMiles,
                    chkRetired, btnAdd, btnUpdate, btnClearForm, btnDelete, btnClose
            });
            FormHelpDialog.ApplyToForm(this);
            RefreshGearGrid();
        }

        /// <summary>
        /// Populates the input fields with the currently selected gear row so its properties can be edited.
        /// </summary>
        private void LoadSelectedGearIntoEditor() {
            if(dgvGear.CurrentRow == null || dgvGear.CurrentRow.Index < 0)
                return;

            string? selectedName = dgvGear.CurrentRow.Cells[0].Value?.ToString();
            GearItem? gear = store.GearList.FirstOrDefault(g => g.Name == selectedName);

            if(gear == null)
                return;

            editingOriginalName = gear.Name;
            txtGearName.Text = gear.Name;
            int catIdx = cmbCategory.Items.IndexOf(gear.Category);
            cmbCategory.SelectedIndex = catIdx >= 0 ? catIdx : 0;
            numInitialMiles.Value = Math.Clamp((decimal)gear.InitialMiles, numInitialMiles.Minimum, numInitialMiles.Maximum);
            numAlertMiles.Value = Math.Clamp((decimal)gear.AlertMiles, numAlertMiles.Minimum, numAlertMiles.Maximum);
            chkRetired.Checked = gear.IsRetired;
            btnUpdate.Enabled = true;
        }

        /// <summary>
        /// Resets the input fields for adding a brand-new shoe or bike.
        /// </summary>
        private void ClearEditorInputs() {
            editingOriginalName = null;
            dgvGear.ClearSelection();
            txtGearName.Clear();
            cmbCategory.SelectedIndex = 0;
            numInitialMiles.Value = 0;
            numAlertMiles.Value = 400;
            chkRetired.Checked = false;
            btnUpdate.Enabled = false;
        }

        /// <summary>
        /// Adds a new shoe or bike entry to the store if the name does not already exist.
        /// </summary>
        private void AddGearItem() {
            string newName = txtGearName.Text.Trim();

            if(string.IsNullOrWhiteSpace(newName))
                return;

            if(store.GearList.Any(g => string.Equals(g.Name, newName, StringComparison.OrdinalIgnoreCase))) {
                MessageBox.Show(this, $"A gear item named '{newName}' already exists. Click 'Update Selected' to modify it.", "Duplicate Gear Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            store.GearList.Add(new GearItem {
                Name = newName,
                Category = cmbCategory.SelectedItem?.ToString() ?? "Running Shoes",
                InitialMiles = (double)numInitialMiles.Value,
                AlertMiles = (double)numAlertMiles.Value,
                IsRetired = chkRetired.Checked
            });
            WorkoutHelper.Save(store);
            ClearEditorInputs();
            RefreshGearGrid();
        }

        /// <summary>
        /// Saves edits to the selected gear entry and updates any linked workout notes if the gear was renamed.
        /// </summary>
        private void UpdateSelectedGearItem() {
            // Ensure an existing gear item is currently selected for editing
            if(string.IsNullOrEmpty(editingOriginalName))
                return;

            // Validate that the updated gear name is not empty
            string updatedName = txtGearName.Text.Trim();

            if(string.IsNullOrWhiteSpace(updatedName))
                return;

            // Look up the target gear object in the data store
            GearItem? gear = store.GearList.FirstOrDefault(g => g.Name == editingOriginalName);

            if(gear == null)
                return;

            // Prevent renaming to a name that already belongs to a different gear item
            if(!string.Equals(editingOriginalName, updatedName, StringComparison.OrdinalIgnoreCase) &&
                store.GearList.Any(g => string.Equals(g.Name, updatedName, StringComparison.OrdinalIgnoreCase))) {
                MessageBox.Show(this, $"Another gear item is already named '{updatedName}'.", "Duplicate Gear Name", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                return;
            }

            // Propagate the rename across all saved workout notes so logged mileage remains linked
            if(!string.Equals(editingOriginalName, updatedName, StringComparison.Ordinal)) {
                foreach(var entry in store.NotesByKey.Values) {
                    if(string.Equals(entry.GearName, editingOriginalName, StringComparison.OrdinalIgnoreCase))
                        entry.GearName = updatedName;
                }
            }

            // Apply the updated properties to the gear item and save to disk
            gear.Name = updatedName;
            gear.Category = cmbCategory.SelectedItem?.ToString() ?? "Running Shoes";
            gear.InitialMiles = (double)numInitialMiles.Value;
            gear.AlertMiles = (double)numAlertMiles.Value;
            gear.IsRetired = chkRetired.Checked;
            WorkoutHelper.Save(store);

            // Track the new name and refresh the gear grid with the updated row selected
            editingOriginalName = updatedName;
            RefreshGearGrid(selectGearName: updatedName);
        }

        /// <summary>
        /// Rebuilds the gear mileage table and highlights retired or worn-out gear.
        /// </summary>
        /// <param name="selectGearName">
        /// Optional name of the gear item to highlight as selected after the grid is refreshed.
        /// </param>
        private void RefreshGearGrid(string? selectGearName = null) {
            // Clear existing rows before repopulating from the data store
            dgvGear.Rows.Clear();

            // Calculate cumulative mileage and determine wear status for each gear item
            foreach(GearItem gear in store.GearList) {
                double total = WorkoutHelper.GetTotalGearMiles(store, allWorkouts, gear);

                // Determine wear status label based on retired flag and alert threshold
                string status = gear.IsRetired
                ? "Retired"
                : gear.AlertMiles > 0 && total >= gear.AlertMiles
                ? "⚠ REPLACE / INSPECT"
                : gear.AlertMiles > 0 && total >= gear.AlertMiles * 0.85
                ? "Nearing Limit"
                : "Good";

                // Add the formatted gear metrics row to the DataGridView
                int rowIdx = dgvGear.Rows.Add(
                    gear.Name,
                    gear.Category,
                    $"{gear.InitialMiles:F1} mi",
                    $"{total:F1} mi",
                    $"{gear.AlertMiles:F0} mi",
                    status);

                // Highlight retired items in gray and worn-out items in orange-red
                if(gear.IsRetired)
                    dgvGear.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.Gray;
                else if(status.StartsWith("⚠"))
                    dgvGear.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.OrangeRed;

                if(selectGearName != null && string.Equals(gear.Name, selectGearName, StringComparison.OrdinalIgnoreCase))
                    dgvGear.Rows[rowIdx].Selected = true;
            } // Closes foreach
        } // Closes RefreshGearGrid
    } // Closes GearTrackerForm

    /// <summary>
    /// Themed dialog displaying detected Multi-Sport Brick sessions and Multi-Day Stage Race blocks.
    /// </summary>
    internal sealed class BrickAndStageSummaryForm : Form {

        /// <summary>
        /// Sets the value of Desktop Window Manager (DWM) non-client rendering attributes for a window.
        /// </summary>
        /// <param name="hwnd">The handle to the window for which the attribute value is to be set.</param>
        /// <param name="attr">A flag describing which value to set, specified as a value of the <c>DWMWINDOWATTRIBUTE</c> enumeration.</param>
        /// <param name="attrValue">A pointer to an object containing the attribute value to set.</param>
        /// <param name="attrSize">The size, in bytes, of the attribute value being set via the &lt;paramref name="attrValue"/> parameter.</param>
        /// <returns>If the function succeeds, it returns <c>0</c> (<c>S_OK</c>); otherwise, it returns an <c>HRESULT</c> error code.</returns>
        [DllImport("dwmapi.dll", PreserveSig = true)]

        /// <summary>
        /// Gets or executes <c>DwmSetWindowAttribute</c>.
        /// </summary>
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        /// <summary>
        /// Initializes a new instance of the <see cref="BrickAndStageSummaryForm"/> class and populates the grouped workout table.
        /// </summary>
        /// <param name="events">The List of WorkoutSummary of detected <see cref="GroupedWorkoutEvent"/> bricks and multi-day stage blocks.</param>
        /// <param name="appIcon">The application icon to display in the dialog title bar.</param>
        /// <param name="theme">The active <see cref="AppTheme"/> color scheme.</param>
        /// <param name="darkMode"><see langword="true"/> to apply dark mode colors; otherwise, <see langword="false"/>.</param>
        public BrickAndStageSummaryForm(
            List<GroupedWorkoutEvent> events,
            Icon? appIcon,
            AppTheme theme,
            bool darkMode) {
            // Resolve the active theme colors for light or dark mode
            ThemePalette palette = ThemePalette.Get(theme, darkMode);

            // Configure modal dialog window properties and theme styling
            Text = "Multi-Sport Bricks & Multi-Day Stage Races";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(760, 440);
            Icon = appIcon;
            BackColor = palette.FormBg;
            ForeColor = palette.TextFg;

            // Enable dark mode title bar rendering on Windows 10/11 when active
            if(palette.UseDarkTitleBar) {
                int darkVal = 1;
                DwmSetWindowAttribute(Handle, 20, ref darkVal, sizeof(int));
            }

            // Create instructional header label explaining how sessions are grouped
            var lblInfo = new Label {
                Text = "Automatically links back-to-back workouts (≤ 45 min transition) and consecutive Race/Key stage days:",
                Location = new Point(18, 14),
                AutoSize = true,
                ForeColor = palette.MutedFg
            };

            // Initialize the read-only DataGridView to display grouped bricks and stage races
            var dgvGroups = new DataGridView {
                Location = new Point(18, 42),
                Size = new Size(724, 336),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = palette.CardBg,
                DefaultCellStyle = { BackColor = palette.CardBg, ForeColor = palette.TextFg },
                EnableHeadersVisualStyles = false
            };

            // Style column headers with contrasting text color based on header background brightness
            dgvGroups.ColumnHeadersDefaultCellStyle.BackColor = palette.HeaderBg;
            dgvGroups.ColumnHeadersDefaultCellStyle.ForeColor = palette.HeaderBg.GetBrightness() > 0.6f ? Color.Black : Color.White;

            // Define summary columns for each grouped workout block
            dgvGroups.Columns.Add("colDate", "Date");
            dgvGroups.Columns.Add("colType", "Group Type");
            dgvGroups.Columns.Add("colDisc", "Disciplines / Stages");
            dgvGroups.Columns.Add("colMiles", "Total Miles");
            dgvGroups.Columns.Add("colActive", "Active Time");
            dgvGroups.Columns.Add("colTrans", "Transition / Gap");
            dgvGroups.Columns.Add("colElev", "Ascent (ft)");

            // Populate grid rows from the detected GroupedWorkoutEvent List<WorkoutSummary>
            foreach(var ev in events) {
                dgvGroups.Rows.Add(
                    ev.StartDate.ToString(ev.StartDate.Date == ev.EndDate.Date ? ev.StartDate.ToString(DateFormatManager.CurrentPattern) : $"{ev.StartDate:MM/dd/yyyy} → {ev.EndDate:MM/dd/yyyy}"),
                    ev.GroupType,
                    ev.Disciplines,
                    $"{ev.TotalMiles:F2} mi",
                    $"{(int)ev.ActiveTime.TotalHours}h {ev.ActiveTime.Minutes}m",
                    ev.TransitionOrGapTime > TimeSpan.Zero ? $"{(int)ev.TransitionOrGapTime.TotalMinutes}m {ev.TransitionOrGapTime.Seconds}s" : "--",
                    $"{ev.TotalAscentFeet:N0}");
            }

            // Create and style the Close button
            var btnClose = new Button {
                Text = "Close",
                DialogResult = DialogResult.OK,
                Location = new Point(646, 392),
                Size = new Size(96, 32),
                FlatStyle = FlatStyle.Flat,
                BackColor = palette.SecondaryAccent,
                ForeColor = Color.White
            };

            // Add all controls to the dialog form
            Controls.AddRange(new Control[] { lblInfo, dgvGroups, btnClose });
            FormHelpDialog.ApplyToForm(this);
        }
    }

    /// <summary>
    /// Represents a personal errand, appointment, or chore in the calendar.
    /// </summary>
    public sealed class CalendarItemEntry {
        /// <summary>
        /// Gets or sets the unique identifier.
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString("N");

        /// <summary>
        /// Gets or sets the item title.
        /// </summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets the category (Errand, Appointment, or Chore).
        /// </summary>
        public string Category { get; set; } = "Errand";

        /// <summary>
        /// Gets or sets the scheduled date.
        /// </summary>
        public DateTime Date { get; set; } = DateTime.Today;

        /// <summary>
        /// Gets or sets whether the item is all day.
        /// </summary>
        public bool IsAllDay { get; set; } = true;

        /// <summary>
        /// Gets or sets the optional clock time.
        /// </summary>
        public TimeSpan TimeOfDay { get; set; } = new TimeSpan(9, 0, 0);

        /// <summary>
        /// Gets or sets the recurrence rule (None, Weekly, Bi-Weekly, Monthly).
        /// </summary>
        public string Recurrence { get; set; } = "None";

        /// <summary>
        /// Gets or sets optional notes.
        /// </summary>
        public string Notes { get; set; } = string.Empty;

        /// <summary>
        /// Gets or sets whether the task is completed.
        /// </summary>
        public bool IsCompleted {
            get; set;
        }
    }
}
