using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using AlgoQuest.GameEngines;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class SortingGameForm : GameFormBase
    {
        private static readonly Random Rng = new Random();
        private BaseGameEngine engine;
        private readonly Panel itemsPanel;
        private readonly Button btnLeft;
        private readonly Button btnRight;
        private readonly List<Button> itemButtons = new List<Button>();

        protected override IGameEngine CurrentEngine => engine;

        public SortingGameForm(DataStorageService storage, UserProfile profile, LevelInfo levelInfo)
            : base(storage, profile, levelInfo, 860, 520)
        {
            itemsPanel = new Panel { Location = new Point(20, 116), Size = new Size(820, 145), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            btnLeft = UiStyle.MakeBtn("← Искать левее", new Point(20, 274), new Size(205, 42), UiStyle.Primary, Color.White);
            btnLeft.Click += (s, e) => { if (engine is BinarySearchEngine b) HandleStepResult(b.ChooseDirection(true)); };

            btnRight = UiStyle.MakeBtn("Искать правее →", new Point(240, 274), new Size(205, 42), UiStyle.Primary, Color.White);
            btnRight.Click += (s, e) => { if (engine is BinarySearchEngine b) HandleStepResult(b.ChooseDirection(false)); };

            var btnRandom = UiStyle.MakeBtn("Случайные числа", new Point(650, 274), new Size(190, 42), UiStyle.Neutral, UiStyle.TextDark);
            btnRandom.Click += (s, e) => OnRestartClicked();

            Controls.AddRange(new Control[]
            {
                itemsPanel, btnLeft, btnRight, btnRandom,
                UiStyle.MakeLbl("Журнал шагов:", new Point(20, 374), new Size(160, 22), color: UiStyle.TextMuted)
            });

            OnRestartClicked();
        }

        protected override void OnRestartClicked()
        {
            engine = LevelInfo.Id switch
            {
                1 => new SelectionSortEngine(),
                2 => new InsertionSortEngine(),
                _ => new BinarySearchEngine()
            };
            engine.Initialize(BuildRandomizedLevel());
            ElapsedSeconds = 0;
            TxtLog.Clear();
            AppendLog("Уровень начат со случайным набором чисел.");

            BuildButtons();
            btnLeft.Visible = btnRight.Visible = engine is BinarySearchEngine;
            RefreshView();
            GameTimer.Start();
        }

        private LevelInfo BuildRandomizedLevel()
        {
            int count = LevelInfo.Id == 3 ? 8 : 6;
            var set = new HashSet<int>();
            while (set.Count < count) set.Add(Rng.Next(3, 96));
            var list = set.ToList();

            if (LevelInfo.Id == 3)
            {
                list.Sort();
                int target = list[Rng.Next(list.Count)];
                return new LevelInfo
                {
                    Id = LevelInfo.Id, Title = LevelInfo.Title, Category = LevelInfo.Category,
                    ShortGoal = $"Найдите закрытый сундук весом {target} кг за минимальное число проверок.",
                    TheoryText = LevelInfo.TheoryText, MaxScore = LevelInfo.MaxScore,
                    InitialData = string.Join(",", list), TargetValue = target.ToString()
                };
            }

            if (list.SequenceEqual(list.OrderBy(x => x)))
            {
                (list[0], list[list.Count - 1]) = (list[list.Count - 1], list[0]);
            }

            return new LevelInfo
            {
                Id = LevelInfo.Id, Title = LevelInfo.Title, Category = LevelInfo.Category,
                ShortGoal = LevelInfo.ShortGoal, TheoryText = LevelInfo.TheoryText,
                MaxScore = LevelInfo.MaxScore, InitialData = string.Join(",", list)
            };
        }

        private int[] CurrentArray =>
            (engine as SelectionSortEngine)?.Array ??
            (engine as InsertionSortEngine)?.Array ??
            (engine as BinarySearchEngine)?.Array ?? Array.Empty<int>();

        private void BuildButtons()
        {
            itemsPanel.Controls.Clear();
            itemButtons.Clear();
            int[] data = CurrentArray;
            if (data.Length == 0) return;

            int size = data.Length > 6 ? 76 : 88;
            int gap = data.Length > 6 ? 14 : 22;
            int startX = Math.Max(16, (itemsPanel.ClientSize.Width - (data.Length * size + (data.Length - 1) * gap)) / 2);

            for (int i = 0; i < data.Length; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Location = new Point(startX + i * (size + gap), 18),
                    Size = new Size(size, size),
                    Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 2;
                btn.Click += (s, e) => OnItemClick(idx);

                var lbl = UiStyle.MakeLbl((i + 1).ToString(), new Point(btn.Left, btn.Bottom + 6), new Size(size, 22),
                    new Font("Segoe UI", 9.5f, FontStyle.Bold), UiStyle.TextMuted);
                lbl.TextAlign = ContentAlignment.MiddleCenter;

                itemsPanel.Controls.Add(btn);
                itemsPanel.Controls.Add(lbl);
                itemButtons.Add(btn);
            }
        }

        private void OnItemClick(int index)
        {
            if (engine is SelectionSortEngine sel) HandleStepResult(sel.SelectElement(index));
            else if (engine is InsertionSortEngine ins) HandleStepResult(ins.InsertAt(index));
            else if (engine is BinarySearchEngine bin) HandleStepResult(bin.OpenChest(index));
        }

        protected override void RefreshView()
        {
            UpdateStatusBar();
            int[] data = CurrentArray;

            for (int i = 0; i < itemButtons.Count; i++)
            {
                itemButtons[i].Text = data[i].ToString();
                itemButtons[i].Enabled = !engine.IsCompleted && !engine.IsGameOver;
                itemButtons[i].BackColor = Color.White;
                itemButtons[i].ForeColor = UiStyle.TextDark;
                itemButtons[i].FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            }

            if (engine is SelectionSortEngine sel)
            {
                LblPrompt.Text = $"Найдите минимальный груз в правой части (с позиции {sel.CurrentPosition + 1}) и нажмите на него.";
                for (int i = 0; i < itemButtons.Count; i++)
                {
                    if (i < sel.CurrentPosition || sel.IsCompleted) MarkButton(i, Color.FromArgb(220, 252, 231), UiStyle.Success, false);
                    else if (i == sel.CurrentPosition) MarkButton(i, Color.FromArgb(254, 249, 195), UiStyle.Warning, !sel.IsGameOver);
                }
            }
            else if (engine is InsertionSortEngine ins)
            {
                LblPrompt.Text = !ins.IsCompleted && ins.CurrentIndex < ins.Array.Length
                    ? $"Укажите позицию в левой части (1..{ins.CurrentIndex + 1}), куда вставить выделенный слиток {ins.Array[ins.CurrentIndex]}."
                    : "Все слитки упорядочены!";
                for (int i = 0; i < itemButtons.Count; i++)
                {
                    if (ins.IsCompleted) MarkButton(i, Color.FromArgb(220, 252, 231), UiStyle.Success, false);
                    else if (i < ins.CurrentIndex) MarkButton(i, Color.FromArgb(219, 234, 254), UiStyle.Primary, !ins.IsGameOver);
                    else if (i == ins.CurrentIndex) MarkButton(i, Color.FromArgb(254, 249, 195), UiStyle.Warning, !ins.IsGameOver);
                    else MarkButton(i, Color.FromArgb(241, 245, 249), Color.LightGray, false);
                }
            }
            else if (engine is BinarySearchEngine bin)
            {
                LblPrompt.Text = bin.WaitingCutDecision
                    ? $"Ищем вес {bin.TargetValue}. Выберите «Искать левее» или «Искать правее»."
                    : $"Найдите сундук весом {bin.TargetValue}. Откройте средний сундук в диапазоне [{bin.Left + 1}..{bin.Right + 1}].";
                for (int i = 0; i < itemButtons.Count; i++)
                {
                    itemButtons[i].Text = bin.Revealed[i] ? data[i].ToString() : "?";
                    if (bin.Revealed[i] && data[i] == bin.TargetValue)
                        MarkButton(i, Color.FromArgb(220, 252, 231), UiStyle.Success, false);
                    else if (i < bin.Left || i > bin.Right)
                        MarkButton(i, Color.FromArgb(241, 245, 249), Color.LightGray, false);
                    else
                        MarkButton(i, Color.FromArgb(219, 234, 254), UiStyle.Primary, !bin.WaitingCutDecision && !bin.IsCompleted && !bin.IsGameOver);
                }
                btnLeft.Enabled = btnRight.Enabled = bin.WaitingCutDecision && !bin.IsCompleted && !bin.IsGameOver;
            }
        }

        private void MarkButton(int i, Color back, Color border, bool enabled)
        {
            itemButtons[i].BackColor = back;
            itemButtons[i].FlatAppearance.BorderColor = border;
            itemButtons[i].Enabled = enabled;
        }
    }
}
