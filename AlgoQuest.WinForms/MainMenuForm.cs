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
        private readonly ProgressBar progressBar;
        private readonly Label lblProgress;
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
            ClientSize = new Size(840, 514);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            var topPanel = new Panel { Location = Point.Empty, Size = new Size(840, 78), BackColor = Color.White };
            lblPlayerInfo = UiStyle.MakeLbl("", new Point(20, 10), new Size(440, 24), new Font("Segoe UI", 11.5f, FontStyle.Bold));
            progressBar = new ProgressBar { Location = new Point(20, 42), Size = new Size(250, 18), Maximum = 100 };
            lblProgress = UiStyle.MakeLbl("", new Point(280, 40), new Size(180, 22), new Font("Segoe UI", 9.5f, FontStyle.Bold), UiStyle.TextMuted);

            var btnStats = UiStyle.MakeBtn("Статистика и сертификат", new Point(470, 20), new Size(205, 36), UiStyle.Success, Color.White);
            btnStats.Click += (s, e) => { using var f = new StatsReportForm(storage, profile, levels); f.ShowDialog(this); };

            var btnSwitch = UiStyle.MakeBtn("Сменить профиль", new Point(685, 20), new Size(135, 36), UiStyle.Neutral, UiStyle.TextDark);
            btnSwitch.Click += (s, e) => { DialogResult = DialogResult.Retry; Close(); };
            topPanel.Controls.AddRange(new Control[] { lblPlayerInfo, progressBar, lblProgress, btnStats, btnSwitch });

            lstLevels = new ListBox
            {
                Location = new Point(20, 122), Size = new Size(370, 360),
                DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 58, BorderStyle = BorderStyle.FixedSingle
            };
            lstLevels.DrawItem += LstLevels_DrawItem;
            lstLevels.SelectedIndexChanged += (s, e) => UpdateDetails();
            lstLevels.DoubleClick += (s, e) => LaunchGame();

            var detailPanel = new Panel { Location = new Point(410, 122), Size = new Size(410, 360), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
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
                UiStyle.MakeLbl("Учебные уровни:", new Point(20, 92), new Size(200, 24), new Font("Segoe UI", 11f, FontStyle.Bold)),
                lstLevels, detailPanel
            });

            RefreshUi();
        }

        private LevelInfo SelectedLevel =>
            lstLevels.SelectedIndex >= 0 && lstLevels.SelectedIndex < levels.Count ? levels[lstLevels.SelectedIndex] : null;

        private void RefreshUi()
        {
            int done = profile.CompletedLevelsCount;
            int total = levels.Count;
            int pct = total > 0 ? (int)Math.Round(done * 100.0 / total) : 0;

            lblPlayerInfo.Text = $"Игрок: {profile.PlayerName}   |   Общий счёт: {profile.TotalScore}";
            progressBar.Value = Math.Min(100, pct);
            lblProgress.Text = $"Пройдено {done} из {total} ({pct}%)";

            int prev = lstLevels.SelectedIndex;
            lstLevels.Items.Clear();
            foreach (var level in levels) lstLevels.Items.Add(level);
            if (lstLevels.Items.Count > 0)
                lstLevels.SelectedIndex = prev >= 0 && prev < lstLevels.Items.Count ? prev : 0;
            UpdateDetails();
        }

        private void LstLevels_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstLevels.Items.Count) return;
            var level = (LevelInfo)lstLevels.Items[e.Index];
            var r = profile.GetLevelResult(level.Id);
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            using (var bg = new SolidBrush(Color.White)) e.Graphics.FillRectangle(bg, e.Bounds);

            var card = new Rectangle(e.Bounds.X + 4, e.Bounds.Y + 3, e.Bounds.Width - 8, e.Bounds.Height - 6);
            using (var cardBg = new SolidBrush(selected ? Color.FromArgb(239, 246, 255) : Color.FromArgb(248, 250, 252)))
            using (var border = new Pen(selected ? UiStyle.Primary : Color.FromArgb(226, 232, 240), selected ? 1.8f : 1f))
            {
                e.Graphics.FillRectangle(cardBg, card);
                e.Graphics.DrawRectangle(border, card);
            }

            string mark = r != null && r.IsCompleted ? (r.IsCodeCompleted ? "★" : "✓") : "○";
            Color markColor = r != null && r.IsCompleted ? (r.IsCodeCompleted ? Color.FromArgb(202, 138, 4) : UiStyle.Success) : UiStyle.TextMuted;
            using (var mf = new Font("Segoe UI", 13f, FontStyle.Bold))
            using (var mb = new SolidBrush(markColor))
                e.Graphics.DrawString(mark, mf, mb, card.X + 8, card.Y + 12);

            using (var tf = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (var tb = new SolidBrush(UiStyle.TextDark))
            {
                var titleFmt = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap };
                e.Graphics.DrawString($"{level.Id}. {level.Title}", tf, tb, new RectangleF(card.X + 34, card.Y + 6, card.Width - 42, 20), titleFmt);
            }

            Color catColor = level.Category switch
            {
                LevelCategories.Sorting => UiStyle.Primary,
                LevelCategories.Search => Color.FromArgb(124, 58, 237),
                LevelCategories.DataStructures => Color.FromArgb(13, 148, 136),
                LevelCategories.Graphs => Color.FromArgb(234, 88, 12),
                _ => Color.FromArgb(71, 85, 105)
            };

            var badgeRect = new Rectangle(card.X + 36, card.Y + 29, 130, 18);
            using (var bb = new SolidBrush(catColor)) e.Graphics.FillRectangle(bb, badgeRect);
            using (var bf = new Font("Segoe UI", 8f, FontStyle.Bold))
            using (var btb = new SolidBrush(Color.White))
                e.Graphics.DrawString(level.Category, bf, btb, badgeRect, new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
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
