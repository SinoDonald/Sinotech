using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Sinotech_2025.Common
{
    internal static class FormAppearance
    {
        private static readonly Color Canvas = Color.FromArgb(242, 247, 248);
        private static readonly Color Ink = Color.FromArgb(31, 55, 66);
        private static readonly Color Accent = Color.FromArgb(171, 49, 67);
        private static readonly Color Edge = Color.FromArgb(149, 176, 183);

        internal static void Apply(Form form, Button primary, string title, string steps, string reminder)
        {
            // Some dialogs create or reposition controls after InitializeComponent.
            form.Load += (_, _) => BuildLayout(form, primary, title, steps, reminder);
        }

        private static void BuildLayout(Form form, Button primary, string title, string steps, string reminder)
        {
            bool contrast = SystemInformation.HighContrast;
            if (!contrast)
            {
                form.BackColor = Canvas;
                form.ForeColor = Ink;
                StyleChildren(form, primary);
            }

            Size original = form.ClientSize;
            Rectangle screen = Screen.FromControl(form).WorkingArea;
            Size frame = form.Size - original;
            int availableWidth = Math.Max(1, screen.Width - frame.Width);
            int availableHeight = Math.Max(1, screen.Height - frame.Height);
            int width = Math.Min(availableWidth, Math.Max(original.Width, form.LogicalToDeviceUnits(540)));
            var guide = new FormGuide
            {
                Dock = DockStyle.Top, Height = form.LogicalToDeviceUnits(132),
                GuideTitle = title, Steps = "操作步驟\r\n" + steps, Reminder = "作業提醒\r\n" + reminder
            };

            // Retain the original client rectangle and docking order for designer and runtime controls.
            var body = new Panel { Size = original, Padding = form.Padding, TabIndex = 0 };
            var viewport = new Panel { Dock = DockStyle.Fill, AutoScroll = true, TabIndex = 0 };
            var controls = form.Controls.Cast<Control>().ToArray();
            form.SuspendLayout();
            body.SuspendLayout();
            body.Controls.AddRange(controls);
            viewport.Controls.Add(body);
            form.Padding = Padding.Empty;
            form.Controls.Add(viewport);
            form.Controls.Add(guide);
            int guideHeight = guide.Height;
            form.ClientSize = new Size(width, Math.Min(availableHeight, original.Height + guideHeight));
            body.ResumeLayout(true);
            form.ResumeLayout(true);

            void FitBody()
            {
                Size space = viewport.ClientSize;
                body.Size = new Size(Math.Max(original.Width, space.Width), Math.Max(original.Height, space.Height));
            }
            viewport.ClientSizeChanged += (_, _) => FitBody();
            FitBody();
            if (form.WindowState == FormWindowState.Normal)
            {
                form.Location = new Point(
                    Math.Clamp(form.Left, screen.Left, Math.Max(screen.Left, screen.Right - form.Width)),
                    Math.Clamp(form.Top, screen.Top, Math.Max(screen.Top, screen.Bottom - form.Height)));
            }
        }

        private static void StyleChildren(Control parent, Button primary)
        {
            foreach (Control child in parent.Controls)
            {
                switch (child)
                {
                    case Button button:
                        bool accent = button == primary;
                        button.FlatStyle = FlatStyle.Flat;
                        button.UseVisualStyleBackColor = false;
                        button.BackColor = accent ? Accent : Color.White;
                        button.ForeColor = accent ? Color.White : Ink;
                        button.FlatAppearance.BorderColor = accent ? Accent : Edge;
                        button.FlatAppearance.MouseOverBackColor = accent
                            ? Color.FromArgb(142, 35, 51) : Color.FromArgb(226, 242, 241);
                        break;
                    case GroupBox group:
                        group.BackColor = Color.White;
                        break;
                    case DataGridView grid:
                        grid.EnableHeadersVisualStyles = false;
                        grid.ColumnHeadersDefaultCellStyle.BackColor = Ink;
                        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                        grid.BackgroundColor = Color.White;
                        grid.GridColor = Edge;
                        continue;
                }

                if (child.HasChildren) StyleChildren(child, primary);
            }
        }
    }
}
