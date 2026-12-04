using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using AlgoQuest.GameEngines;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class DijkstraGameForm : GameFormBase
    {
        private DijkstraEngine engine;
        private readonly Panel graphPanel;
        private readonly DataGridView distGrid;
        private readonly Button btnUpdateDist;
        private readonly Button btnKeepDist;
        private readonly Dictionary<string, Button> nodeButtons = new Dictionary<string, Button>();

        private readonly Dictionary<string, Point> nodePositions = new Dictionary<string, Point>
        {
            { "A", new Point(70, 150) }, { "B", new Point(195, 65) }, { "C", new Point(195, 235) },
            { "D", new Point(345, 65) }, { "E", new Point(445, 150) }
        };

        protected override IGameEngine CurrentEngine => engine;

        public DijkstraGameForm(DataStorageService storage, UserProfile profile, LevelInfo levelInfo)
            : base(storage, profile, levelInfo, 880, 580)
        {
            graphPanel = new Panel { Location = new Point(20, 112), Size = new Size(515, 296), BackColor = Color.White, BorderStyle = BorderStyle.FixedSingle };
            graphPanel.Paint += GraphPanel_Paint;
            graphPanel.MouseClick += GraphPanel_MouseClick;

            distGrid = new DataGridView
            {
                Location = new Point(555, 140), Size = new Size(305, 170),
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White
            };
            distGrid.Columns.Add("Node", "Вершина");
            distGrid.Columns.Add("Dist", "dist[]");
            distGrid.Columns.Add("Prev", "Откуда");
            distGrid.Columns.Add("State", "Статус");

            btnUpdateDist = UiStyle.MakeBtn("Обновить расстояние", new Point(555, 320), new Size(305, 40), UiStyle.Primary, Color.White);
            btnUpdateDist.Click += (s, e) => SubmitStep(engine.RelaxNeighbor(true));

            btnKeepDist = UiStyle.MakeBtn("Оставить без изменений", new Point(555, 368), new Size(305, 40), UiStyle.Neutral, UiStyle.TextDark);
            btnKeepDist.Click += (s, e) => SubmitStep(engine.RelaxNeighbor(false));

            string[] names = { "A", "B", "C", "D", "E" };
            for (int i = 0; i < names.Length; i++)
            {
                string name = names[i];
                var btn = UiStyle.MakeBtn(name, new Point(160 + i * 74, 416), new Size(64, 34), UiStyle.Neutral, UiStyle.TextDark);
                btn.Click += (s, e) => SubmitStep(engine.SelectNextNode(name));
                nodeButtons[name] = btn;
                Controls.Add(btn);
            }

            Controls.AddRange(new Control[]
            {
                graphPanel,
                UiStyle.MakeLbl("Таблица расстояний от A:", new Point(555, 112), new Size(305, 24), new Font("Segoe UI", 10f, FontStyle.Bold)),
                distGrid, btnUpdateDist, btnKeepDist,
                UiStyle.MakeLbl("Выбрать вершину:", new Point(20, 420), new Size(135, 28))
            });

            OnRestartClicked();
        }

        protected override void OnRestartClicked()
        {
            engine = new DijkstraEngine();
            engine.Initialize(LevelInfo);
            ElapsedSeconds = 0;
            TxtLog.Clear();
            AppendLog("Уровень начат. Выберите первую вершину с минимальным расстоянием (A).");
            RefreshView();
            GameTimer.Start();
        }

        private void SubmitStep(GameStepResult res) =>
            HandleStepResult(res, res.IsLevelCompleted ? $"Кратчайший путь: {engine.GetShortestPath(engine.TargetNode)} (длина {engine.Distances[engine.TargetNode]})" : null);

        private void GraphPanel_MouseClick(object sender, MouseEventArgs e)
        {
            if (engine == null || !engine.IsWaitingNodeSelection || engine.IsCompleted || engine.IsGameOver) return;
            foreach (var kv in nodePositions)
            {
                int dx = e.X - kv.Value.X, dy = e.Y - kv.Value.Y;
                if (dx * dx + dy * dy <= 28 * 28) { SubmitStep(engine.SelectNextNode(kv.Key)); return; }
            }
        }

        private void GraphPanel_Paint(object sender, PaintEventArgs e)
        {
            if (engine == null) return;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var centerFmt = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };

            foreach (var edge in engine.Edges)
            {
                if (!nodePositions.TryGetValue(edge.From, out var p1) || !nodePositions.TryGetValue(edge.To, out var p2)) continue;
                bool onPath = IsOnShortestPath(edge.From, edge.To);
                bool active = !onPath && !engine.IsWaitingNodeSelection &&
                    ((edge.From == engine.CurrentNode && edge.To == engine.ActiveNeighbor) || (edge.To == engine.CurrentNode && edge.From == engine.ActiveNeighbor));

                Color edgeColor = onPath ? UiStyle.Success : (active ? UiStyle.Warning : Color.FromArgb(148, 163, 184));
                float width = onPath ? 5f : (active ? 4f : 2.5f);
                using (var pen = new Pen(edgeColor, width))
                    g.DrawLine(pen, p1, p2);

                var badge = new Rectangle((p1.X + p2.X) / 2 - 13, (p1.Y + p2.Y) / 2 - 11, 26, 22);
                Color badgeBg = onPath ? Color.FromArgb(220, 252, 231) : (active ? Color.FromArgb(254, 240, 138) : Color.White);
                Color badgeBorder = onPath ? UiStyle.Success : (active ? UiStyle.Warning : Color.LightGray);
                using (var bg = new SolidBrush(badgeBg))
                using (var bp = new Pen(badgeBorder, 1.5f))
                {
                    g.FillRectangle(bg, badge);
                    g.DrawRectangle(bp, badge);
                }
                using var f = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                using var tb = new SolidBrush(UiStyle.TextDark);
                g.DrawString(edge.Weight.ToString(), f, tb, badge, centerFmt);
            }

            foreach (string node in engine.Nodes)
            {
                if (!nodePositions.TryGetValue(node, out var c)) continue;
                var rect = new Rectangle(c.X - 24, c.Y - 24, 48, 48);
                Color fill = Color.FromArgb(219, 234, 254), border = UiStyle.Primary;
                if (node == engine.CurrentNode) { fill = Color.FromArgb(254, 240, 138); border = UiStyle.Warning; }
                else if (node == engine.ActiveNeighbor) { fill = Color.FromArgb(254, 215, 170); border = Color.FromArgb(234, 88, 12); }
                else if (engine.Visited.Contains(node)) { fill = Color.FromArgb(220, 252, 231); border = UiStyle.Success; }

                using (var brush = new SolidBrush(fill))
                using (var pen = new Pen(border, 3f))
                {
                    g.FillEllipse(brush, rect);
                    g.DrawEllipse(pen, rect);
                }

                using var nf = new Font("Segoe UI", 12f, FontStyle.Bold);
                using var tb = new SolidBrush(UiStyle.TextDark);
                g.DrawString(node, nf, tb, rect, centerFmt);

                string dStr = engine.Distances[node] == DijkstraEngine.Infinity ? "∞" : engine.Distances[node].ToString();
                using var df = new Font("Segoe UI", 9f, FontStyle.Bold);
                using var db = new SolidBrush(UiStyle.Primary);
                g.DrawString("d=" + dStr, df, db, c.X, c.Y + 26, new StringFormat { Alignment = StringAlignment.Center });
            }
        }

        protected override void RefreshView()
        {
            UpdateStatusBar();
            if (engine.IsWaitingNodeSelection)
            {
                LblPrompt.Text = "Шаг 1: Выберите непосещённую вершину с наименьшим расстоянием dist[].";
            }
            else
            {
                int w = engine.GetEdgeWeight(engine.CurrentNode, engine.ActiveNeighbor);
                int sum = engine.Distances[engine.CurrentNode] + w;
                string cur = engine.Distances[engine.ActiveNeighbor] == DijkstraEngine.Infinity ? "∞" : engine.Distances[engine.ActiveNeighbor].ToString();
                LblPrompt.Text = $"Шаг 2: Из {engine.CurrentNode} ({engine.Distances[engine.CurrentNode]}) в {engine.ActiveNeighbor} (ребро {w}): {sum} vs {cur}. Обновить?";
            }

            distGrid.Rows.Clear();
            foreach (string n in engine.Nodes)
            {
                string d = engine.Distances[n] == DijkstraEngine.Infinity ? "∞" : engine.Distances[n].ToString();
                string p = string.IsNullOrEmpty(engine.Previous[n]) ? "—" : engine.Previous[n];
                distGrid.Rows.Add(n, d, p, engine.Visited.Contains(n) ? "Посещена" : "Ожидает");
            }
            distGrid.ClearSelection();

            btnUpdateDist.Enabled = btnKeepDist.Enabled = !engine.IsWaitingNodeSelection && !engine.IsCompleted && !engine.IsGameOver;
            foreach (var kv in nodeButtons)
            {
                bool can = engine.IsWaitingNodeSelection && !engine.Visited.Contains(kv.Key) && !engine.IsCompleted && !engine.IsGameOver;
                kv.Value.Enabled = can;
                kv.Value.BackColor = engine.Visited.Contains(kv.Key) ? Color.FromArgb(220, 252, 231) : (can ? Color.FromArgb(219, 234, 254) : UiStyle.Neutral);
            }
            graphPanel.Invalidate();
            graphPanel.Update();
        }

        private bool IsOnShortestPath(string a, string b)
        {
            if (engine == null || !engine.IsCompleted) return false;
            for (string cur = engine.TargetNode; !string.IsNullOrEmpty(cur); cur = engine.Previous.GetValueOrDefault(cur))
            {
                string prev = engine.Previous.GetValueOrDefault(cur);
                if ((prev == a && cur == b) || (prev == b && cur == a)) return true;
            }
            return false;
        }
    }
}
