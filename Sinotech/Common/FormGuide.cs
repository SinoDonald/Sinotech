using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Sinotech.Common
{
    public sealed class FormGuide : UserControl
    {
        private readonly Label heading;
        private readonly Label steps;
        private readonly Label reminder;

        public FormGuide()
        {
            TabStop = false;
            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1,
                Padding = new Padding(8, 5, 8, 5), BackColor = SystemColors.ControlLightLight };
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            steps = Card(Color.FromArgb(236, 242, 249));
            reminder = Card(Color.FromArgb(252, 240, 236));
            cards.Controls.Add(steps, 0, 0);
            cards.Controls.Add(reminder, 1, 0);
            heading = new Header { Dock = DockStyle.Top, Height = 50, TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(16, 0, 0, 0), ForeColor = SystemColors.HighlightText };
            SetFont(heading, 15, FontStyle.Bold);
            Controls.Add(cards);
            Controls.Add(heading);
        }

        private sealed class Header : Label
        {
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (SystemInformation.HighContrast || Width < 1 || Height < 1)
                {
                    e.Graphics.Clear(SystemColors.Highlight);
                    return;
                }
                using var brush = new LinearGradientBrush(ClientRectangle, Color.FromArgb(28, 46, 75),
                    Color.FromArgb(65, 81, 119), 0f);
                e.Graphics.FillRectangle(brush, ClientRectangle);
                using var accent = new SolidBrush(Color.Coral);
                e.Graphics.FillRectangle(accent, 0, 0, 5, Height);
            }
        }

        private static Label Card(Color surface)
        {
            var label = new Label { Dock = DockStyle.Fill, Margin = new Padding(3),
                Padding = new Padding(10, 3, 8, 3), TextAlign = ContentAlignment.MiddleLeft,
                ForeColor = SystemInformation.HighContrast ? SystemColors.WindowText : Color.FromArgb(36, 54, 76),
                BackColor = SystemInformation.HighContrast ? SystemColors.Window : surface, UseMnemonic = false };
            SetFont(label, 9, FontStyle.Regular);
            return label;
        }

        private static void SetFont(Control control, float size, FontStyle style)
        {
            var font = new Font("Microsoft JhengHei UI", size, style);
            control.Font = font;
            control.Disposed += (sender, args) => font.Dispose();
        }

        public string GuideTitle { get => heading.Text; set => heading.Text = value; }
        public string Steps { get => steps.Text; set => steps.Text = value; }
        public string Reminder { get => reminder.Text; set => reminder.Text = value; }
    }
}
