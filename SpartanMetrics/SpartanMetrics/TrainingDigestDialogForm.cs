using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace SpartanMetrics
{
    /// <summary>
    /// Dialog displaying Weekly or Monthly Training Digest reports.
    /// </summary>
    public class TrainingDigestDialogForm : Form
    {
        private readonly ComboBox cmb = new();
        private readonly TextBox txt = new();
    /// <summary>
    /// Initializes a new instance of TrainingDigestDialogForm.
    /// </summary>
    public TrainingDigestDialogForm(IEnumerable<WorkoutSummary> w, IReadOnlyList<(DateTime Date, double Ctl, double Atl, double Tsb)> pmc, IReadOnlyList<DailyBiometricRecord> bio, IReadOnlyList<PainLogEntry> pain, bool metric)
        {
            Text = "SpartanMetrics - Weekly & Monthly Training Digest";
            Size = new Size(760, 520);
            StartPosition = FormStartPosition.CenterParent;
            var bar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 40, Padding = new Padding(8, 6, 8, 4) };
            cmb.DropDownStyle = ComboBoxStyle.DropDownList;
            cmb.Items.AddRange(new object[] { "Weekly Digest (Last 7 Days)", "Monthly Digest (Last 30 Days)" });
            cmb.SelectedIndex = 0;
            cmb.Width = 210;
            var btnCopy = new Button { Text = "Copy Report", Width = 110 };
            btnCopy.Click += (_, _) => Clipboard.SetText(txt.Text);
            var btnSave = new Button { Text = "Export .MD...", Width = 110 };
            btnSave.Click += (_, _) => { using var sfd = new SaveFileDialog { Filter = "Markdown (*.md)*|K.md|Text (*.xt)|*.xt", FileName = $"Digest_{DateTime.Today:yyyyMMdd}.md" }; if (sfd.ShowDialog(this) == DialogResult.OK) File.WriteAllText(sfd.FileName, txt.Text); };
            bar.Controls.Add(cmb);
            bar.Controls.Add(btnCopy);
            bar.Controls.Add(btnSave); var btnClose = new Button { Text = "Close", Width = 90 }; btnClose.Click += (_, _) => Close(); CancelButton = btnClose; bar.Controls.Add(btnClose);
            txt.Dock = DockStyle.Fill;
            txt.Multiline = true;
            txt.ReadOnly = true;
            txt.ScrollBars = ScrollBars.Vertical;
            txt.Font = new Font("Consolas", 10f);
            Controls.Add(txt);
            Controls.Add(bar);
            void RefreshReport() { bool m = cmb.SelectedIndex == 1; txt.Text = TrainingDigestGenerator.BuildDigestReport(m ? "Monthly Training Digest" : "Weekly Training Digest", DateTime.Today.AddDays(m ? -29 : -6), DateTime.Today, w, pmc, bio, pain, metric); }
            cmb.SelectedIndexChanged += (_, _) => RefreshReport();
            RefreshReport();
        }
    }
}


