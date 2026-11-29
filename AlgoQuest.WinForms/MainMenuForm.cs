using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class MainMenuForm : Form
    {
        private readonly DataStorageService storage;
        private readonly UserProfile profile;
        private readonly List<LevelInfo> levels;

        private readonly Label lblPlayerInfo;
        private readonly ListBox lstLevels;
        private readonly Label lblTitle;
        private readonly Label lblCategory;
        private readonly Label lblGoal;
        private readonly Label lblStats;

        public MainMenuForm(DataStorageService storage, UserProfile profile)
        {
            this.storage = storage;
            this.profile = profile;
            levels = storage.LoadLevels();

            Text = "AlgoQuest — Главное меню";
            ClientSize = new Size(840, 500);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            var topPanel = new Panel { Location = Point.Empty, Size = new Size(840, 64), BackColor = Color.White };
            lblPlayerInfo = UiStyle.MakeLbl("", new Point(20, 18), new Size(440, 28), new Font("Segoe UI", 11.5f, FontStyle.Bold));

            var btnStats = UiStyle.MakeBtn("Статистика и сертификат", new Point(470, 14), new Size(205, 36), UiStyle.Success, Color.White);
            btnStats.Click += (s, e) => { using var f = new StatsReportForm(storage, profile, levels); f.ShowDialog(this); };

            var btnSwitch = UiStyle.MakeBtn("Сменить профиль", new Point(685, 14), new Size(135, 36), UiStyle.Neutral, UiStyle.TextDark);
            btnSwitch.Click += (s, e) => { DialogResult = DialogResult.Retry; Close(); };
            topPanel.Controls.AddRange(new Control[] { lblPlayerInfo, btnStats, btnSwitch });

            lstLevels = new ListBox { Location = new Point(20, 112), Size = new Size(370, 360), Font = new Font("Segoe UI", 10.5f), ItemHeight = 32 };
            lstLevels.SelectedIndexChanged += (s, e) => UpdateDetails();
            lstLevels.DoubleClick += (s, e) => LaunchGame();

            var detailPanel = new Panel { Location = new Point(410, 112), Size = new Size(410, 360), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            lblTitle = UiStyle.MakeLbl("", new Point(20, 20), new Size(370, 52), new Font("Segoe UI", 13f, FontStyle.Bold), UiStyle.Primary);
            lblCategory = UiStyle.MakeLbl("", new Point(20, 76), new Size(370, 24), new Font("Segoe UI", 9.5f, FontStyle.Bold), UiStyle.TextMuted);
            lblGoal = UiStyle.MakeLbl("", new Point(20, 112), new Size(370, 100));
            lblStats = UiStyle.MakeLbl("", new Point(20, 224), new Size(370, 56), color: UiStyle.TextMuted);

            var btnTheory = UiStyle.MakeBtn("Теория", new Point(20, 296), new Size(112, 44), UiStyle.Neutral, UiStyle.TextDark);
            btnTheory.Click += (s, e) => OpenDialog(() => new TheoryDialogForm(SelectedLevel));

            var btnCode = UiStyle.MakeBtn("Код (C#)", new Point(142, 296), new Size(118, 44), UiStyle.Warning, UiStyle.TextDark);
            btnCode.Click += (s, e) => OpenDialog(() => new CodePracticeForm(storage, profile, SelectedLevel));

            var btnPlay = UiStyle.MakeBtn("Играть", new Point(270, 296), new Size(120, 44), UiStyle.Primary, Color.White);
            btnPlay.Click += (s, e) => LaunchGame();

            detailPanel.Controls.AddRange(new Control[] { lblTitle, lblCategory, lblGoal, lblStats, btnTheory, btnCode, btnPlay });
            Controls.AddRange(new Control[]
            {
                topPanel,
                UiStyle.MakeLbl("Учебные уровни:", new Point(20, 82), new Size(200, 24), new Font("Segoe UI", 11f, FontStyle.Bold)),
                lstLevels, detailPanel
            });

            RefreshUi();
        }

        private LevelInfo SelectedLevel =>
            lstLevels.SelectedIndex >= 0 && lstLevels.SelectedIndex < levels.Count ? levels[lstLevels.SelectedIndex] : null;

        private void RefreshUi()
        {
            lblPlayerInfo.Text = $"Игрок: {profile.PlayerName}   |   Общий счёт: {profile.TotalScore}   |   Пройдено: {profile.CompletedLevelsCount}/{levels.Count}";
            int prev = lstLevels.SelectedIndex;
            lstLevels.Items.Clear();
            foreach (var level in levels)
            {
                var r = profile.GetLevelResult(level.Id);
                string mark = r != null && r.IsCompleted ? (r.IsCodeCompleted ? "★" : "✓") : "○";
                lstLevels.Items.Add($"{mark}  {level.Id}. {level.Title}");
            }
            if (lstLevels.Items.Count > 0)
                lstLevels.SelectedIndex = prev >= 0 && prev < lstLevels.Items.Count ? prev : 0;
            UpdateDetails();
        }

        private void UpdateDetails()
        {
            var level = SelectedLevel;
            if (level == null) return;

            lblTitle.Text = level.Title;
            lblCategory.Text = "Категория: " + level.Category;
            lblGoal.Text = level.ShortGoal;

            var r = profile.GetLevelResult(level.Id);
            string codeState = r != null && r.IsCodeCompleted ? "Выполнен ✓" : "Не выполнен";
            lblStats.Text = r != null && r.IsCompleted
                ? $"Статус: Пройден   |   Код (C#): {codeState}\nЛучший счёт: {r.BestScore}   |   Мин. время: {r.BestTimeSeconds} сек."
                : $"Статус: Не пройден   |   Код (C#): {codeState}\nМаксимальный балл за игру: {level.MaxScore}";
        }

        private void OpenDialog(Func<Form> factory)
        {
            if (SelectedLevel == null) return;
            using (var form = factory()) form.ShowDialog(this);
            RefreshUi();
        }

        private void LaunchGame()
        {
            var level = SelectedLevel;
            if (level == null) return;

            OpenDialog(() => level.Id switch
            {
                <= 3 => new SortingGameForm(storage, profile, level),
                4 => new StackQueueGameForm(storage, profile, level),
                5 => new DijkstraGameForm(storage, profile, level),
                _ => new CartRunnerForm(storage, profile, level)
            });
        }
    }
}
