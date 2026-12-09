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

            var theoryBox = new Panel
            {
                Location = new Point(20, 92),
                Size = new Size(600, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                AutoScroll = true,
                Padding = new Padding(12),
                TabStop = false
            };

            var lblTheory = new Label
            {
                AutoSize = true,
                MaximumSize = new Size(555, 0),
                ForeColor = UiStyle.TextDark,
                Font = new Font("Segoe UI", 10.5f),
                Text = levelInfo.TheoryText.Replace("\n", Environment.NewLine)
            };
            theoryBox.Controls.Add(lblTheory);

            var btnClose = UiStyle.MakeBtn("Понятно, закрыть", new Point(440, 406), new Size(180, 38), UiStyle.Primary, Color.White);
            btnClose.Click += (s, e) => Close();
            AcceptButton = btnClose;

            Controls.AddRange(new Control[]
            {
                UiStyle.MakeLbl($"Уровень {levelInfo.Id}: {levelInfo.Title}", new Point(20, 14), new Size(600, 30), new Font("Segoe UI", 14f, FontStyle.Bold), UiStyle.Primary),
                UiStyle.MakeLbl($"Категория: {levelInfo.Category} | {levelInfo.ShortGoal}", new Point(20, 46), new Size(600, 40), color: UiStyle.TextMuted),
                theoryBox, btnClose
            });

            ActiveControl = btnClose;
        }
    }
}
