using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace SpartanMetrics;

/// <summary>
/// Gets or executes <c>MainForm</c>.
/// </summary>
public partial class MainForm {
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll")] private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

    /// <summary>
    /// Gets or executes <c>InitializeCustomTitleBar</c>.
    /// </summary>
    private void InitializeCustomTitleBar() {
        FormBorderStyle = FormBorderStyle.None;
        MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
        var bar = new Panel { Name = "customTitleBar", Dock = DockStyle.Top, Height = 42, BackColor = Color.FromArgb(245, 247, 250) };
        var logo = new PictureBox { Size = new Size(32, 32), Location = new Point(10, 5), SizeMode = PictureBoxSizeMode.Zoom, Image = CreateMenuIcon("aboutApp") };
        var lbl = new Label { Text = Text, AutoSize = false, UseMnemonic = false, Location = new Point(50, 0), Height = 42, Width = 720, TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 10.5f), ForeColor = Color.FromArgb(30, 41, 59) };

        Button SysBtn(string g, int off, bool cls, Action act) {
            var b = new Button { Text = g, Size = new Size(46, 42), Location = new Point(bar.Width - off, 0), Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11f), ForeColor = Color.FromArgb(30, 41, 59), BackColor = Color.Transparent, TabStop = false };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = cls ? Color.FromArgb(232, 17, 35) : Color.FromArgb(226, 232, 240);
            b.MouseEnter += (_, _) => { if(cls) b.ForeColor = Color.White; };
            b.MouseLeave += (_, _) => { if(cls) b.ForeColor = Color.FromArgb(30, 41, 59); };
            b.Click += (_, _) => act();
            return b;
        }

        void Drag(object? s, MouseEventArgs e) {
            if(e.Button != MouseButtons.Left)
                return;

            if(e.Clicks == 2) {
                MaximizedBounds = Screen.FromHandle(Handle).WorkingArea;
                WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized;
                return;
            }

            ReleaseCapture();
            SendMessage(Handle, 0xA1, 0x2, 0);
        }
        bar.MouseDown += Drag;
        logo.MouseDown += Drag;
        lbl.MouseDown += Drag;
        bar.Controls.AddRange(new Control[] { logo, lbl, SysBtn("—", 138, false, () => WindowState = FormWindowState.Minimized), SysBtn("☐", 92, false, () => { MaximizedBounds = Screen.FromHandle(Handle).WorkingArea; WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized; }), SysBtn("✕", 46, true, () => Close()) });
        Controls.Add(bar);
        bar.SendToBack();
        mainMenuStrip.ParentChanged += (_, _) => bar.SendToBack();
        this.Layout += (_, _) => { if(Controls.GetChildIndex(bar) != Controls.Count - 1) bar.SendToBack(); };
    }
}

