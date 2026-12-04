using System;
using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class CodePracticeForm : Form
    {
        public CodePracticeForm(DataStorageService storage, UserProfile profile, LevelInfo levelInfo)
        {
            var service = new CodeChallengeService();
            var challenge = service.GetChallenge(levelInfo.Id, levelInfo.Title);

            Text = $"Написание кода (C#) — Уровень {levelInfo.Id}: {levelInfo.Title}";
            ClientSize = new Size(880, 640);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            var editorBack = Color.FromArgb(30, 41, 59);
            var roFore = Color.FromArgb(148, 163, 184);
            var codeFont = new Font("Consolas", 11f);
            var container = new Panel { Location = new Point(20, 100), Size = new Size(840, 360), BackColor = editorBack, BorderStyle = BorderStyle.FixedSingle };

            var txtPrefix = new TextBox { Location = new Point(8, 6), Size = new Size(822, 42), Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = editorBack, ForeColor = roFore, Font = codeFont, Text = challenge.PrefixCode };
            var txtEditor = new TextBox { Location = new Point(8, 50), Size = new Size(822, 276), Multiline = true, AcceptsReturn = true, AcceptsTab = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.FromArgb(15, 23, 42), ForeColor = Color.White, Font = codeFont, Text = challenge.StarterTemplate };
            var txtSuffix = new TextBox { Location = new Point(8, 330), Size = new Size(822, 24), Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, BackColor = editorBack, ForeColor = roFore, Font = codeFont, Text = challenge.SuffixCode };
            container.Controls.AddRange(new Control[] { txtPrefix, txtEditor, txtSuffix });

            var txtConsole = new TextBox { Location = new Point(20, 538), Size = new Size(840, 88), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.White };

            var btnCheck = UiStyle.MakeBtn("Скомпилировать и проверить", new Point(20, 472), new Size(245, 40), UiStyle.Success, Color.White);
            btnCheck.Click += (s, e) =>
            {
                var res = service.ValidateCode(levelInfo.Id, txtEditor.Text);
                txtConsole.AppendText(res.Message + Environment.NewLine);
                txtConsole.SelectionStart = txtConsole.TextLength;
                txtConsole.ScrollToCaret();
                if (!res.IsValid) return;

                bool already = profile.GetLevelResult(levelInfo.Id)?.IsCodeCompleted ?? false;
                profile.MarkCodeCompleted(levelInfo.Id, levelInfo.Title, challenge.BonusScore);
                storage.SaveOrUpdateProfile(profile);
                string body = res.Message + (already ? "" : $"\n\nНачислено +{challenge.BonusScore} бонусных баллов!");
                using var victoryDlg = new VictoryDialogForm("ВСЕ ТЕСТЫ ПРОЙДЕНЫ!", body, false);
                victoryDlg.ShowDialog(this);
                Close();
            };

            var btnHint = UiStyle.MakeBtn("Подсказка", new Point(277, 472), new Size(125, 40), UiStyle.Warning, UiStyle.TextDark);
            btnHint.Click += (s, e) => txtConsole.AppendText("Подсказка: " + challenge.HintText + Environment.NewLine);

            var btnSol = UiStyle.MakeBtn("Пример решения", new Point(414, 472), new Size(155, 40), UiStyle.Neutral, UiStyle.TextDark);
            btnSol.Click += (s, e) => { txtEditor.Text = challenge.ExampleSolution; txtConsole.AppendText("Вставлен эталонный код для изучения." + Environment.NewLine); };

            var btnReset = UiStyle.MakeBtn("Очистить", new Point(581, 472), new Size(125, 40), UiStyle.Neutral, UiStyle.TextDark);
            btnReset.Click += (s, e) => txtEditor.Text = challenge.StarterTemplate;

            var btnClose = UiStyle.MakeBtn("Закрыть", new Point(720, 472), new Size(140, 40), UiStyle.Primary, Color.White);
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                UiStyle.MakeLbl("Суть в коде: " + challenge.ConceptLink, new Point(20, 12), new Size(840, 40), new Font("Segoe UI", 10f, FontStyle.Bold), UiStyle.Primary),
                UiStyle.MakeLbl("Задача: " + challenge.TaskDescription, new Point(20, 54), new Size(840, 40)),
                container, btnCheck, btnHint, btnSol, btnReset, btnClose,
                UiStyle.MakeLbl("Консоль компилятора и тестов:", new Point(20, 516), new Size(280, 20), color: UiStyle.TextMuted),
                txtConsole
            });
        }
    }
}
