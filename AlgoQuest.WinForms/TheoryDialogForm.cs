using System;
using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.Models;

namespace AlgoQuest.WinForms
{
    public class TheoryDialogForm : Form
    {
        public TheoryDialogForm(LevelInfo levelInfo)
        {
            Text = "Теория — " + levelInfo.Title;
            ClientSize = new Size(640, 460);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            var txtTheory = new TextBox
            {
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical,
                BackColor = Color.White, ForeColor = UiStyle.TextDark,
                Font = new Font("Segoe UI", 10.5f),
                Location = new Point(20, 92), Size = new Size(600, 300),
                Text = levelInfo.TheoryText.Replace("\n", Environment.NewLine),
                SelectionLength = 0
            };

            var btnClose = UiStyle.MakeBtn("Понятно, закрыть", new Point(440, 406), new Size(180, 38), UiStyle.Primary, Color.White);
            btnClose.Click += (s, e) => Close();
            AcceptButton = btnClose;

            Controls.AddRange(new Control[]
            {
                UiStyle.MakeLbl($"Уровень {levelInfo.Id}: {levelInfo.Title}", new Point(20, 14), new Size(600, 30), new Font("Segoe UI", 14f, FontStyle.Bold), UiStyle.Primary),
                UiStyle.MakeLbl($"Категория: {levelInfo.Category} | {levelInfo.ShortGoal}", new Point(20, 46), new Size(600, 40), color: UiStyle.TextMuted),
                txtTheory, btnClose
            });
        }
    }
}
