using System;
using System.Collections.Generic;
using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public class GraphEdge
    {
        public string From { get; }
        public string To { get; }
        public int Weight { get; }

        public GraphEdge(string from, string to, int weight)
        {
            From = from;
            To = to;
            Weight = weight;
        }
    }

    public class DijkstraEngine : BaseGameEngine
    {
        public const int Infinity = int.MaxValue;

        public List<string> Nodes { get; private set; }
        public List<GraphEdge> Edges { get; private set; }
        public Dictionary<string, int> Distances { get; private set; }
        public Dictionary<string, string> Previous { get; private set; }
        public HashSet<string> Visited { get; private set; }
        public string StartNode { get; private set; }
        public string TargetNode { get; private set; }
        public string CurrentNode { get; private set; }
        public List<string> PendingNeighbors { get; private set; }

        public string ActiveNeighbor => PendingNeighbors != null && PendingNeighbors.Count > 0 ? PendingNeighbors[0] : null;
        public bool IsWaitingNodeSelection => string.IsNullOrEmpty(CurrentNode) || PendingNeighbors.Count == 0;

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            Nodes = new List<string>();
            Edges = new List<GraphEdge>();
            Distances = new Dictionary<string, int>();
            Previous = new Dictionary<string, string>();
            Visited = new HashSet<string>();
            PendingNeighbors = new List<string>();
            CurrentNode = null;

            ParseGraph(levelInfo.InitialData);
            if (Nodes.Count == 0) ParseGraph("A-B:4,A-C:2,B-C:1,B-D:5,C-D:8,C-E:10,D-E:2");

            StartNode = Nodes[0];
            TargetNode = !string.IsNullOrWhiteSpace(levelInfo.TargetValue) && Nodes.Contains(levelInfo.TargetValue.Trim())
                ? levelInfo.TargetValue.Trim()
                : Nodes[Nodes.Count - 1];

            foreach (string node in Nodes)
            {
                Distances[node] = node == StartNode ? 0 : Infinity;
                Previous[node] = null;
            }
        }

        private void ParseGraph(string data)
        {
            if (string.IsNullOrWhiteSpace(data)) return;
            foreach (string raw in data.Split(',', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] wSplit = raw.Trim().Split(':');
                if (wSplit.Length != 2) continue;
                string[] nSplit = wSplit[0].Split('-');
                if (nSplit.Length != 2 || !int.TryParse(wSplit[1].Trim(), out int weight)) continue;

                string from = nSplit[0].Trim();
                string to = nSplit[1].Trim();
                if (!Nodes.Contains(from)) Nodes.Add(from);
                if (!Nodes.Contains(to)) Nodes.Add(to);
                Edges.Add(new GraphEdge(from, to, weight));
            }
            Nodes.Sort(StringComparer.Ordinal);
        }

        public int GetEdgeWeight(string a, string b)
        {
            foreach (var edge in Edges)
                if ((edge.From == a && edge.To == b) || (edge.From == b && edge.To == a)) return edge.Weight;
            return Infinity;
        }

        public string GetExpectedNextNode()
        {
            string bestNode = null;
            int bestDist = Infinity;
            foreach (string node in Nodes)
            {
                if (!Visited.Contains(node) && Distances[node] < bestDist)
                {
                    bestDist = Distances[node];
                    bestNode = node;
                }
            }
            return bestNode;
        }

        public GameStepResult SelectNextNode(string nodeName)
        {
            if (IsCompleted || IsGameOver) return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            if (!IsWaitingNodeSelection) return RegisterMistake($"Сначала проверьте соседа {ActiveNeighbor} вершины {CurrentNode}.");
            if (Visited.Contains(nodeName)) return RegisterMistake($"Вершина {nodeName} уже посещена.");

            string expected = GetExpectedNextNode();
            if (nodeName != expected)
                return RegisterMistake($"Ошибка: нужно выбрать непосещенную вершину с минимальным dist ({expected} = {Distances[expected]}).");

            Visited.Add(nodeName);
            CurrentNode = nodeName;

            if (nodeName == TargetNode)
                return RegisterSuccess(true, $"Победа! Кратчайший путь до {TargetNode}: {GetShortestPath(TargetNode)} (длина {Distances[TargetNode]}).");

            PendingNeighbors.Clear();
            foreach (string candidate in Nodes)
                if (!Visited.Contains(candidate) && GetEdgeWeight(nodeName, candidate) < Infinity) PendingNeighbors.Add(candidate);

            if (PendingNeighbors.Count == 0)
            {
                CurrentNode = null;
                return RegisterSuccess(false, $"Выбрана вершина {nodeName}. Непосещенных соседей нет — выберите следующую вершину.");
            }

            return RegisterSuccess(false, $"Выбрана вершина {nodeName} (dist = {Distances[nodeName]}). Проверьте соседа {ActiveNeighbor}.");
        }

        public GameStepResult RelaxNeighbor(bool shouldUpdate)
        {
            if (IsCompleted || IsGameOver) return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            if (IsWaitingNodeSelection) return RegisterMistake("Сначала выберите ближайшую непосещенную вершину.");

            string neighbor = ActiveNeighbor;
            int w = GetEdgeWeight(CurrentNode, neighbor);
            int candidate = Distances[CurrentNode] + w;
            int current = Distances[neighbor];
            bool needsUpdate = candidate < current;

            if (shouldUpdate != needsUpdate)
            {
                string curStr = current == Infinity ? "∞" : current.ToString();
                return RegisterMistake(needsUpdate
                    ? $"Ошибка: {Distances[CurrentNode]} + {w} = {candidate} < {curStr}, нужно обновить расстояние до {neighbor}!"
                    : $"Ошибка: {Distances[CurrentNode]} + {w} = {candidate} >= {curStr}, обновлять не нужно.");
            }

            string msg;
            if (needsUpdate)
            {
                Distances[neighbor] = candidate;
                Previous[neighbor] = CurrentNode;
                msg = $"Верно! Расстояние до {neighbor} обновлено: {candidate}.";
            }
            else
            {
                msg = $"Верно! Расстояние до {neighbor} оставлено прежним.";
            }

            PendingNeighbors.RemoveAt(0);
            if (PendingNeighbors.Count == 0)
            {
                CurrentNode = null;
                msg += " Выберите следующую ближайшую вершину.";
            }
            else
            {
                msg += $" Следующий сосед: {ActiveNeighbor}.";
            }

            return RegisterSuccess(false, msg);
        }

        public string GetShortestPath(string target)
        {
            var path = new List<string>();
            for (string step = target; !string.IsNullOrEmpty(step); step = Previous.GetValueOrDefault(step))
                path.Insert(0, step);
            return string.Join(" → ", path);
        }

        public override string GetHint()
        {
            if (IsCompleted || IsGameOver) return "Игра завершена.";
            if (IsWaitingNodeSelection)
            {
                string exp = GetExpectedNextNode();
                return $"Выберите вершину {exp} (минимальное расстояние {Distances[exp]}).";
            }

            int w = GetEdgeWeight(CurrentNode, ActiveNeighbor);
            int cand = Distances[CurrentNode] + w;
            int cur = Distances[ActiveNeighbor];
            string curStr = cur == Infinity ? "∞" : cur.ToString();
            return cand < cur
                ? $"{Distances[CurrentNode]} + {w} = {cand} < {curStr} — нажмите «Обновить расстояние»."
                : $"{Distances[CurrentNode]} + {w} = {cand} >= {curStr} — нажмите «Оставить без изменений».";
        }
    }
}
