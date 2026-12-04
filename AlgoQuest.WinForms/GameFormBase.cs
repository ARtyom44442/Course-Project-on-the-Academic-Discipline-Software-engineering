using System;
using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.GameEngines;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class GameFormBase : Form
    {
        protected readonly DataStorageService Storage;
        protected readonly UserProfile Profile;
        protected readonly LevelInfo LevelInfo;

        protected Timer GameTimer;
        private readonly Timer flashTimer;
        protected int ElapsedSeconds;
        protected Label LblStatus;
        protected Label LblPrompt;
        protected TextBox TxtLog;

        protected virtual IGameEngine CurrentEngine => null;

        protected GameFormBase() { }

        protected GameFormBase(DataStorageService storage, UserProfile profile, LevelInfo levelInfo, int width, int height)
        {
            Storage = storage;
            Profile = profile;
            LevelInfo = levelInfo;

            Text = $"Уровень {levelInfo.Id}: {levelInfo.Title}";
            ClientSize = new Size(width, height);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            var topBar = new Panel { Location = Point.Empty, Size = new Size(width, 56), BackColor = Color.White };
            LblStatus = UiStyle.MakeLbl("", new Point(20, 15), new Size(width - 360, 28), new Font("Segoe UI", 11.5f, FontStyle.Bold));

            var btnTheory = UiStyle.MakeBtn("Теория", new Point(width - 330, 11), new Size(95, 34), UiStyle.Neutral, UiStyle.TextDark);
            btnTheory.Click += (s, e) => { using var dlg = new TheoryDialogForm(LevelInfo); dlg.ShowDialog(this); };

            var btnHint = UiStyle.MakeBtn("Подсказка", new Point(width - 225, 11), new Size(105, 34), UiStyle.Warning, UiStyle.TextDark);
            btnHint.Click += (s, e) => { if (CurrentEngine != null) AppendLog("Подсказка: " + CurrentEngine.GetHint()); };

            var btnRestart = UiStyle.MakeBtn("Заново", new Point(width - 110, 11), new Size(90, 34), UiStyle.Neutral, UiStyle.TextDark);
            btnRestart.Click += (s, e) => { flashTimer.Stop(); ResetPromptStyle(); OnRestartClicked(); };

            topBar.Controls.AddRange(new Control[] { LblStatus, btnTheory, btnHint, btnRestart });

            LblPrompt = UiStyle.MakeLbl("", new Point(20, 68), new Size(width - 40, 38), new Font("Segoe UI", 11f, FontStyle.Bold), UiStyle.Primary);
            LblPrompt.TextAlign = ContentAlignment.MiddleLeft;
            LblPrompt.Padding = new Padding(6, 0, 6, 0);

            TxtLog = new TextBox
            {
                Location = new Point(20, height - 122),
                Size = new Size(width - 40, 108),
                Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, BackColor = Color.White
            };

            GameTimer = new Timer { Interval = 1000 };
            GameTimer.Tick += (s, e) => { ElapsedSeconds++; UpdateStatusBar(); };

            flashTimer = new Timer { Interval = 900 };
            flashTimer.Tick += (s, e) => { ResetPromptStyle(); flashTimer.Stop(); };

            FormClosing += (s, e) => { GameTimer.Stop(); flashTimer.Stop(); };

            Controls.AddRange(new Control[] { topBar, LblPrompt, TxtLog });
        }

        protected virtual void OnRestartClicked() { }
        protected virtual void RefreshView() { }

        protected void UpdateStatusBar()
        {
            var eng = CurrentEngine;
            LblStatus.Text = $"Время: {ElapsedSeconds} сек.   |   Очки: {eng?.CurrentScore ?? 0}   |   Жизни: {(eng != null ? UiStyle.FormatLives(eng.LivesLeft, eng.MaxLives) : "♥ ♥ ♥")}";
        }

        protected void AppendLog(string message)
        {
            TxtLog.AppendText(message + Environment.NewLine);
            TxtLog.SelectionStart = TxtLog.TextLength;
            TxtLog.ScrollToCaret();
        }

        private void ResetPromptStyle()
        {
            LblPrompt.BackColor = UiStyle.Background;
            LblPrompt.ForeColor = UiStyle.Primary;
        }

        private void FlashPrompt(bool success)
        {
            LblPrompt.BackColor = success ? Color.FromArgb(220, 252, 231) : Color.FromArgb(254, 226, 226);
            LblPrompt.ForeColor = success ? Color.FromArgb(22, 101, 52) : Color.FromArgb(153, 27, 27);
            flashTimer.Stop();
            flashTimer.Start();
        }

        protected void HandleStepResult(GameStepResult result, string victoryExtra = null)
        {
            AppendLog(result.Message);
            RefreshView();
            FlashPrompt(result.IsValidStep);

            if (result.IsLevelCompleted && CurrentEngine != null)
            {
                GameTimer.Stop();
                flashTimer.Stop();
                Profile.RecordLevelAttempt(LevelInfo.Id, LevelInfo.Title, CurrentEngine.CurrentScore, ElapsedSeconds, true);
                Storage.SaveOrUpdateProfile(Profile);

                string details = string.IsNullOrEmpty(victoryExtra) ? "" : victoryExtra + "\n\n";
                string body = $"{LevelInfo.Title}\n\n{details}Счёт: {CurrentEngine.CurrentScore}   |   Время: {ElapsedSeconds} сек.";

                using var victoryDlg = new VictoryDialogForm("УРОВЕНЬ ПРОЙДЕН!", body, true);
                if (victoryDlg.ShowDialog(this) == DialogResult.Yes)
                {
                    using var codeForm = new CodePracticeForm(Storage, Profile, LevelInfo);
                    codeForm.ShowDialog(this);
                }

                Close();
            }
            else if (CurrentEngine != null && CurrentEngine.IsGameOver)
            {
                GameTimer.Stop();
                flashTimer.Stop();
                MessageBox.Show("Закончились жизни! Нажмите «Заново», чтобы попробовать ещё раз.",
                    "Попытка не удалась", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
