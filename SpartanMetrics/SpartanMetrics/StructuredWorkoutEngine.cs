// Author: Christina Austin | Date: December 25, 2026
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
namespace SpartanMetrics {
    /// <summary>
    /// Builds structured interval workouts and exports Garmin (.fit), Zwift (.zwo), and Wahoo (.mrc) files.
    /// </summary>
    internal static class StructuredWorkoutEngine {
        /// <summary>
        /// Supported structural segments within a workout.
        /// </summary>
        public enum StepKind {
            Warmup, Steady, Intervals, Cooldown
        }

        /// <summary>
        /// Represents a single structured workout segment or interval block.
        /// </summary>
        /// <param name="Kind">Segment type.</param><param name="Name">Display label.</param><param name="Minutes">Work duration in minutes.</param><param name="PctFtp">Target intensity as % FTP or % Threshold.</param><param name="Repeats">Repeat count for intervals.</param><param name="OffMinutes">Recovery duration in minutes.</param><param name="OffPctFtp">Recovery intensity percentage.</param>
        public sealed record WorkoutStep(StepKind Kind, string Name, double Minutes, int PctFtp, int Repeats = 1, double OffMinutes = 0, int OffPctFtp = 55);

        /// <summary>
        /// Calculates total duration in minutes and estimated Training Stress Score (TSS).
        /// </summary>
        /// <param name="steps">Ordered workout steps.</param><returns>Tuple of total minutes and estimated TSS.</returns>
        public static (double TotalMin, double EstTss) ComputeMetrics(IEnumerable<WorkoutStep> steps) {
            double min = 0, tss = 0;

            foreach(var s in steps) {
                if(s.Kind == StepKind.Intervals) {
                    double onH = (s.Minutes * s.Repeats) / 60.0, offH = (s.OffMinutes * s.Repeats) / 60.0, ifOn = s.PctFtp / 100.0, ifOff = s.OffPctFtp / 100.0;
                    min += (s.Minutes + s.OffMinutes) * s.Repeats;
                    tss += onH * ifOn * ifOn * 100.0 + offH * ifOff * ifOff * 100.0;
                }
                else {
                    double h = s.Minutes / 60.0, ifc = s.PctFtp / 100.0;
                    min += s.Minutes;
                    tss += h * ifc * ifc * 100.0;
                }
            }

            return (min, tss);
        }

        /// <summary>
        /// Computes a standard Garmin FIT protocol CRC-16 checksum.
        /// </summary>
        /// <param name="b">Byte buffer.</param><param name="len">Number of bytes to checksum.</param><returns>16-bit FIT CRC value.</returns>
        private static ushort FitCrc(byte[] b, int len) {
            ushort[] t = { 0, 0xCC01, 0xD801, 0x1400, 0xF001, 0x3C00, 0x2800, 0xE401, 0xA001, 0x6C00, 0x7800, 0xB401, 0x5000, 0x9C01, 0x8801, 0x4400 };
            ushort crc = 0;

            for(int i = 0; i < len; i++) {
                byte ch = b[i];
                ushort tmp = t[crc & 0xF];
                crc = (ushort)((crc >> 4) & 0x0FFF);
                crc = (ushort)(crc ^ tmp ^ t[ch & 0xF]);
                tmp = t[crc & 0xF];
                crc = (ushort)((crc >> 4) & 0x0FFF);
                crc = (ushort)(crc ^ tmp ^ t[(ch >> 4) & 0xF]);
            }

            return crc;
        }

        /// <summary>
        /// Encodes the workout into a binary Garmin FIT Workout file.
        /// </summary>
        /// <param name="title">Workout title.</param><param name="sport">Sport name (Bike or Run).</param><param name="steps">Workout steps.</param><returns>Complete FIT binary payload.</returns>
        public static byte[] ToGarminFit(string title, string sport, IEnumerable<WorkoutStep> steps) {
            var list = steps.ToList();
            using var body = new System.IO.MemoryStream();
            byte sp = (byte)(sport.Equals("Swim", StringComparison.OrdinalIgnoreCase) ? 5 : (sport.Equals("Run", StringComparison.OrdinalIgnoreCase) ? 1 : 2));
            body.Write(new byte[] { 0x40, 0, 0, 0, 0, 3, 0, 2, 0, 0x00, 0x01, 0x01, 0x02, 0x84, 0x04, 0x04, 0x86, 0x00, 5, 0x2B, 0x01, 0x01, 0, 0, 0, 0 });
            body.Write(new byte[] { 0x41, 0, 0, 27, 0, 3, 4, 1, 0x00, 5, 1, 0x00, 6, 2, 0x84, 0x01, sp, 0, 0, (byte)list.Count, 0 });

            for(int i = 0; i < list.Count; i++) {
                var s = list[i];
                uint ms = (uint)Math.Round(s.Minutes * 60000);
                byte[] d = BitConverter.GetBytes(ms);
                uint lo = (uint)(s.PctFtp + 95), hi = (uint)(s.PctFtp + 105);
                byte[] loB = BitConverter.GetBytes(lo), hiB = BitConverter.GetBytes(hi);
                body.Write(new byte[] { 0x42, 0, 0, 26, 0, 5, 254, 2, 0x84, 1, 1, 0x00, 2, 4, 0x86, 3, 1, 0x00, 4, 4, 0x86, 5, 4, 0x86, (byte)i, (byte)(i >> 8), 0, d[0], d[1], d[2], d[3], 4, loB[0], loB[1], loB[2], loB[3], hiB[0], hiB[1], hiB[2], hiB[3] });
            }

            byte[] bd = body.ToArray();
            uint dl = (uint)bd.Length;
            var hdr = new byte[] { 14, 0x20, 0x58, 0x08, (byte)dl, (byte)(dl >> 8), (byte)(dl >> 16), (byte)(dl >> 24), (byte)'.', (byte)'F', (byte)'I', (byte)'T', 0, 0 };
            ushort hc = FitCrc(hdr, 12);
            hdr[12] = (byte)hc;
            hdr[13] = (byte)(hc >> 8);
            var full = new byte[14 + bd.Length + 2];
            Buffer.BlockCopy(hdr, 0, full, 0, 14);
            Buffer.BlockCopy(bd, 0, full, 14, bd.Length);
            ushort fc = FitCrc(full, 14 + bd.Length);
            full[^2] = (byte)fc;
            full[^1] = (byte)(fc >> 8);
            return full;
        }

        /// <summary>
        /// Serializes the workout into Zwift XML (.zwo) format.
        /// </summary>
        /// <param name="title">Workout title.</param><param name="sport">Sport name.</param><param name="steps">Workout steps.</param><returns>Zwift .zwo XML text.</returns>
        public static string ToZwiftZwo(string title, string sport, IEnumerable<WorkoutStep> steps) {
            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n<workout_file>\n  <author>SpartanMetrics</author>");
            sb.AppendLine($"  <name>{System.Security.SecurityElement.Escape(title)}</name>\n  <sportType>{sport.ToLowerInvariant()}</sportType>\n  <workout>");

            foreach(var s in steps) {
                int sec = (int)Math.Round(s.Minutes * 60);
                string ps = (s.PctFtp / 100.0).ToString("0.00", CultureInfo.InvariantCulture);
                if(s.Kind == StepKind.Warmup)
                    sb.AppendLine($"    <Warmup Duration=\"{sec}\" PowerLow=\"0.50\" PowerHigh=\"{ps}\"/>");
                else if(s.Kind == StepKind.Cooldown)
                    sb.AppendLine($"    <Cooldown Duration=\"{sec}\" PowerLow=\"{ps}\" PowerHigh=\"0.45\"/>");
                else if(s.Kind == StepKind.Intervals) {
                    int osec = (int)Math.Round(s.OffMinutes * 60);
                    string ops = (s.OffPctFtp / 100.0).ToString("0.00", CultureInfo.InvariantCulture);
                    sb.AppendLine($"    <IntervalsT Repeat=\"{s.Repeats}\" OnDuration=\"{sec}\" OffDuration=\"{osec}\" OnPower=\"{ps}\" OffPower=\"{ops}\"/>");
                }
                else
                    sb.AppendLine($"    <SteadyState Duration=\"{sec}\" Power=\"{ps}\"/>");
            }

            sb.AppendLine("  </workout>\n</workout_file>");
            return sb.ToString();
        }

        /// <summary>
        /// Serializes the workout into Wahoo KICKR / TrainerRoad (.mrc) format.
        /// </summary>
        /// <param name="title">Workout title.</param><param name="steps">Workout steps.</param><returns>Formatted .mrc course text.</returns>
        public static string ToMrc(string title, IEnumerable<WorkoutStep> steps) {
            var sb = new StringBuilder();
            sb.AppendLine($"[COURSE HEADER]\nVERSION = 2\nUNITS = ENGLISH\nDESCRIPTION = {title}\nFILE NAME = {title}.mrc\nMINUTES PERCENT\n[END COURSE HEADER]\n[COURSE DATA]");
            double t = 0;

            foreach(var s in steps) {
                if(s.Kind == StepKind.Intervals) {
                    for(int i = 0; i < s.Repeats; i++) {
                        sb.AppendLine($"{t:0.00}\t{s.PctFtp}");
                        t += s.Minutes;
                        sb.AppendLine($"{t:0.00}\t{s.PctFtp}");
                        sb.AppendLine($"{t:0.00}\t{s.OffPctFtp}");
                        t += s.OffMinutes;
                        sb.AppendLine($"{t:0.00}\t{s.OffPctFtp}");
                    }
                }
                else {
                    int p0 = s.Kind == StepKind.Warmup ? 50 : s.PctFtp, p1 = s.Kind == StepKind.Cooldown ? 45 : s.PctFtp;
                    sb.AppendLine($"{t:0.00}\t{p0}");
                    t += s.Minutes;
                    sb.AppendLine($"{t:0.00}\t{p1}");
                }
            }

            sb.AppendLine("[END COURSE DATA]");
            return sb.ToString();
        }
    }
}

