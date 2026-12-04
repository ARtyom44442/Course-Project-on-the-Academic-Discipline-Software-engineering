using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.GameEngines;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class CartRunnerForm : GameFormBase
    {
        private CartRunnerEngine engine;
        private readonly Timer stepTimer;
        private readonly Label[,] cells = new Label[5, 5];
        private readonly NumericUpDown numRepeat;
        private readonly ListBox lstProgram;
        private readonly ComboBox cmbSpeed;
        private readonly Button btnRunStop;

        protected override IGameEngine CurrentEngine => engine;

        public CartRunnerForm(DataStorageService storage, UserProfile profile, LevelInfo levelInfo)
            : base(storage, profile, levelInfo, 860, 580)
        {
            LblPrompt.Text = "Составьте маршрут от S до E в обход завалов (#) и нажмите «Старт».";
            var gridPanel = new Panel { Location = new Point(20, 108), Size = new Size(340, 338), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };

            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    cells[r, c] = new Label
                    {
                        Location = new Point(14 + c * 62, 14 + r * 62), Size = new Size(58, 58),
                        BorderStyle = BorderStyle.FixedSingle, TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Segoe UI", 15f, FontStyle.Bold)
                    };
                    gridPanel.Controls.Add(cells[r, c]);
                }
            }

            numRepeat = new NumericUpDown { Location = new Point(500, 108), Size = new Size(65, 28), Minimum = 1, Maximum = 4, Value = 1 };

            var btnFwd = UiStyle.MakeBtn("Вперёд", new Point(385, 144), new Size(180, 38), UiStyle.Primary, Color.White);
            btnFwd.Click += (s, e) => AddCmd(CartCommandType.Forward);

            var btnLeft = UiStyle.MakeBtn("Поворот налево", new Point(385, 190), new Size(180, 38), UiStyle.Neutral, UiStyle.TextDark);
            btnLeft.Click += (s, e) => AddCmd(CartCommandType.TurnLeft);

            var btnRight = UiStyle.MakeBtn("Поворот направо", new Point(385, 236), new Size(180, 38), UiStyle.Neutral, UiStyle.TextDark);
            btnRight.Click += (s, e) => AddCmd(CartCommandType.TurnRight);

            var btnResetCart = UiStyle.MakeBtn("Вернуть на старт", new Point(385, 292), new Size(180, 36), UiStyle.Neutral, UiStyle.TextDark);
            btnResetCart.Click += (s, e) => { StopRun(); engine.ResetCart(); RefreshView(); };

            cmbSpeed = new ComboBox { Location = new Point(385, 364), Size = new Size(180, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbSpeed.Items.AddRange(new object[] { "Медленно (600 мс)", "Нормально (350 мс)", "Быстро (150 мс)" });
            cmbSpeed.SelectedIndex = 1;
            cmbSpeed.SelectedIndexChanged += (s, e) => stepTimer.Interval = cmbSpeed.SelectedIndex == 0 ? 600 : (cmbSpeed.SelectedIndex == 2 ? 150 : 350);

            var btnStep = UiStyle.MakeBtn("Шаг", new Point(385, 404), new Size(85, 38), UiStyle.Warning, UiStyle.TextDark);
            btnStep.Click += (s, e) => StepOnce();

            btnRunStop = UiStyle.MakeBtn("Старт", new Point(478, 404), new Size(87, 38), UiStyle.Success, Color.White);
            btnRunStop.Click += BtnRunStop_Click;

            lstProgram = new ListBox { Location = new Point(585, 108), Size = new Size(255, 288) };

            var btnDel = UiStyle.MakeBtn("Удалить", new Point(585, 404), new Size(122, 38), UiStyle.Neutral, UiStyle.TextDark);
            btnDel.Click += (s, e) => { if (lstProgram.SelectedIndex >= 0) { StopRun(); engine.RemoveCommandAt(lstProgram.SelectedIndex); engine.ResetCart(); RefreshView(); } };

            var btnClr = UiStyle.MakeBtn("Очистить", new Point(715, 404), new Size(125, 38), UiStyle.Danger, Color.White);
            btnClr.Click += (s, e) => { StopRun(); engine.ClearProgram(); RefreshView(); };

            stepTimer = new Timer { Interval = 350 };
            stepTimer.Tick += (s, e) => StepOnce();
            FormClosing += (s, e) => stepTimer.Stop();

            Controls.AddRange(new Control[]
            {
                gridPanel, UiStyle.MakeLbl("Повтор (цикл):", new Point(385, 110), new Size(110, 26)), numRepeat,
                btnFwd, btnLeft, btnRight, btnResetCart,
                UiStyle.MakeLbl("Скорость:", new Point(385, 338), new Size(100, 22)), cmbSpeed,
                btnStep, btnRunStop, lstProgram, btnDel, btnClr
            });

            OnRestartClicked();
        }

        protected override void OnRestartClicked()
        {
            StopRun();
            engine = new CartRunnerEngine();
            engine.Initialize(LevelInfo);
            ElapsedSeconds = 0;
            TxtLog.Clear();
            AppendLog("Уровень начат. Составьте маршрут от S до E.");
            RefreshView();
            GameTimer.Start();
        }

        private void AddCmd(CartCommandType type)
        {
            if (engine.IsCompleted || engine.IsGameOver) return;
            StopRun();
            engine.AddCommand(type, (int)numRepeat.Value);
            numRepeat.Value = 1;
            RefreshView();
        }

        private void BtnRunStop_Click(object sender, System.EventArgs e)
        {
            if (stepTimer.Enabled) { StopRun(); return; }
            if (engine.IsCompleted || engine.IsGameOver) return;
            if (engine.Program.Count == 0)
            {
                AppendLog("Сначала добавьте команды в программу.");
                return;
            }
            stepTimer.Start();
            btnRunStop.Text = "Стоп";
            btnRunStop.BackColor = UiStyle.Danger;
        }

        private void StopRun()
        {
            stepTimer?.Stop();
            if (btnRunStop != null) { btnRunStop.Text = "Старт"; btnRunStop.BackColor = UiStyle.Success; }
        }

        private void StepOnce()
        {
            var res = engine.ExecuteNextStep();
            if (!res.IsValidStep || res.IsLevelCompleted || engine.IsGameOver) StopRun();
            HandleStepResult(res);
        }

        protected override void RefreshView()
        {
            UpdateStatusBar();
            string[] arrows = { "▲", "▶", "▼", "◀" };

            for (int r = 0; r < engine.Rows; r++)
            {
                for (int c = 0; c < engine.Cols; c++)
                {
                    var cell = cells[r, c];
                    char ch = engine.Grid[r, c];
                    if (r == engine.CartRow && c == engine.CartCol)
                    {
                        cell.Text = arrows[(int)engine.Direction];
                        cell.BackColor = Color.FromArgb(250, 204, 21);
                        cell.ForeColor = UiStyle.TextDark;
                    }
                    else if (ch == '#') { cell.Text = "#"; cell.BackColor = Color.FromArgb(51, 65, 85); cell.ForeColor = Color.White; }
                    else if (ch == 'E') { cell.Text = "E"; cell.BackColor = UiStyle.Success; cell.ForeColor = Color.White; }
                    else if (ch == 'S') { cell.Text = "S"; cell.BackColor = Color.FromArgb(219, 234, 254); cell.ForeColor = UiStyle.Primary; }
                    else { cell.Text = ""; cell.BackColor = Color.White; cell.ForeColor = UiStyle.TextDark; }
                }
            }

            lstProgram.Items.Clear();
            for (int i = 0; i < engine.Program.Count; i++) lstProgram.Items.Add($"{i + 1}. {engine.Program[i]}");
            if (engine.CurrentCommandIndex >= 0 && engine.CurrentCommandIndex < lstProgram.Items.Count)
                lstProgram.SelectedIndex = engine.CurrentCommandIndex;
        }
    }
}
