using System.Drawing;
using System.Windows.Forms;

namespace AlgoQuest.WinForms
{
    internal static class UiStyle
    {
        public static readonly Color Background = Color.FromArgb(245, 247, 251);
        public static readonly Color Primary = Color.FromArgb(37, 99, 235);
        public static readonly Color Success = Color.FromArgb(22, 163, 74);
        public static readonly Color Warning = Color.FromArgb(234, 179, 8);
        public static readonly Color Danger = Color.FromArgb(220, 38, 38);
        public static readonly Color Neutral = Color.FromArgb(226, 232, 240);
        public static readonly Color TextDark = Color.FromArgb(15, 23, 42);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);

        public static Button MakeBtn(string text, Point loc, Size size, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text, Location = loc, Size = size,
                BackColor = back, ForeColor = fore,
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 10f, FontStyle.Bold)
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Label MakeLbl(string text, Point loc, Size size, Font font = null, Color? color = null) => new Label
        {
            Text = text, Location = loc, Size = size,
            Font = font ?? new Font("Segoe UI", 10f),
            ForeColor = color ?? TextDark
        };

        public static string FormatLives(int left, int max)
        {
            string s = string.Empty;
            for (int i = 0; i < max; i++) s += i < left ? "♥ " : "♡ ";
            return s.TrimEnd();
        }
    }
}
