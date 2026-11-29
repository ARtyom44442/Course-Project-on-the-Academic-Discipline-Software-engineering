using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.GameEngines;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class StackQueueGameForm : GameFormBase
    {
        private StackQueueEngine engine;
        private readonly Panel incomingPanel;
        private readonly Panel storagePanel;
        private readonly Panel unloadedPanel;
        private readonly Button btnLoadNext;

        protected override IGameEngine CurrentEngine => engine;

        public StackQueueGameForm(DataStorageService storage, UserProfile profile, LevelInfo levelInfo)
            : base(storage, profile, levelInfo, 860, 540)
        {
            incomingPanel = new Panel { Location = new Point(20, 140), Size = new Size(250, 200), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            storagePanel = new Panel { Location = new Point(305, 140), Size = new Size(250, 200), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            unloadedPanel = new Panel { Location = new Point(590, 140), Size = new Size(250, 200), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            btnLoadNext = UiStyle.MakeBtn("Загрузить контейнер в трюм →", new Point(20, 350), new Size(250, 40), UiStyle.Primary, Color.White);
            btnLoadNext.Click += (s, e) => HandleStepResult(engine.LoadNext());

            var bold = new Font("Segoe UI", 10f, FontStyle.Bold);
            Controls.AddRange(new Control[]
            {
                UiStyle.MakeLbl("1. Входной поток", new Point(20, 112), new Size(250, 24), bold),
                UiStyle.MakeLbl("2. Трюм (нажмите при выгрузке)", new Point(305, 112), new Size(250, 24), bold),
                UiStyle.MakeLbl("3. Выгружено", new Point(590, 112), new Size(250, 24), bold),
                incomingPanel, storagePanel, unloadedPanel, btnLoadNext,
                UiStyle.MakeLbl("Журнал шагов:", new Point(20, 396), new Size(160, 20), color: UiStyle.TextMuted)
            });

            OnRestartClicked();
        }

        protected override void OnRestartClicked()
        {
            engine = new StackQueueEngine();
            engine.Initialize(LevelInfo);
            ElapsedSeconds = 0;
            TxtLog.Clear();
            AppendLog("Уровень начат. Этап 1: Стек (LIFO), затем Этап 2: Очередь (FIFO).");
            RefreshView();
            GameTimer.Start();
        }

        protected override void RefreshView()
        {
            UpdateStatusBar();
            string mode = engine.CurrentMode == DataStructureMode.Stack
                ? "Этап 1 из 2: СТЕК (LIFO — последним загружен, первым выгружен)"
                : "Этап 2 из 2: ОЧЕРЕДЬ (FIFO — первым загружен, первым выгружен)";
            LblPrompt.Text = mode + (engine.IsLoadingPhase ? " — Погрузка" : " — Выгрузка");
            btnLoadNext.Enabled = engine.IsLoadingPhase && !engine.IsCompleted && !engine.IsGameOver;

            incomingPanel.Controls.Clear();
            for (int i = 0; i < engine.Incoming.Count; i++)
            {
                var lbl = UiStyle.MakeLbl("Контейнер " + engine.Incoming[i], new Point(16, 14 + i * 44), new Size(216, 36),
                    new Font("Segoe UI", 10.5f, FontStyle.Bold));
                lbl.BackColor = i == 0 ? Color.FromArgb(219, 234, 254) : Color.FromArgb(241, 245, 249);
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                incomingPanel.Controls.Add(lbl);
            }

            storagePanel.Controls.Clear();
            for (int i = 0; i < engine.Storage.Count; i++)
            {
                int idx = i;
                int row = engine.Storage.Count - 1 - i;
                var btn = UiStyle.MakeBtn($"Контейнер {engine.Storage[i]} (#{i + 1})", new Point(16, 14 + row * 44),
                    new Size(216, 38), Color.FromArgb(254, 249, 195), UiStyle.TextDark);
                btn.Enabled = !engine.IsLoadingPhase && !engine.IsCompleted && !engine.IsGameOver;
                btn.Click += (s, e) => HandleStepResult(engine.UnloadFromStorage(idx));
                storagePanel.Controls.Add(btn);
            }

            unloadedPanel.Controls.Clear();
            for (int i = 0; i < engine.Unloaded.Count; i++)
            {
                var lbl = UiStyle.MakeLbl($"{i + 1}. Выгружен: {engine.Unloaded[i]}", new Point(16, 14 + i * 44), new Size(216, 36),
                    new Font("Segoe UI", 10.5f, FontStyle.Bold));
                lbl.BackColor = Color.FromArgb(220, 252, 231);
                lbl.BorderStyle = BorderStyle.FixedSingle;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                unloadedPanel.Controls.Add(lbl);
            }
        }
    }
}
