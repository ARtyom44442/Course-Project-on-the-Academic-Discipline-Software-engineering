using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using AlgoQuest.Models;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace AlgoQuest.Services
{
    public class CartBot
    {
        private readonly char[,] grid;
        private readonly int rows;
        private readonly int cols;
        public int Row { get; private set; }
        public int Col { get; private set; }
        public int Dir { get; private set; } = 1;
        public int Steps { get; private set; }
        public bool IsAtFinish => grid[Row, Col] == 'E';

        public CartBot(string mapData)
        {
            string[] rowStr = mapData.Split(';');
            rows = rowStr.Length;
            cols = rowStr[0].Split(',').Length;
            grid = new char[rows, cols];
            for (int r = 0; r < rows; r++)
            {
                string[] cells = rowStr[r].Split(',');
                for (int c = 0; c < cols; c++)
                {
                    grid[r, c] = cells[c].Trim()[0];
                    if (grid[r, c] == 'S') { Row = r; Col = c; }
                }
            }
        }

        public void TurnLeft() { Dir = (Dir + 3) % 4; Steps++; }
        public void TurnRight() { Dir = (Dir + 1) % 4; Steps++; }

        public void MoveForward()
        {
            if (++Steps > 100) throw new InvalidOperationException("Превышен лимит в 100 шагов (возможен бесконечный цикл).");
            int nr = Row + (Dir == 2 ? 1 : Dir == 0 ? -1 : 0);
            int nc = Col + (Dir == 1 ? 1 : Dir == 3 ? -1 : 0);
            if (nr < 0 || nr >= rows || nc < 0 || nc >= cols)
                throw new InvalidOperationException($"Выход за пределы поля 5x5 в шаге {Steps}!");
            if (grid[nr, nc] == '#')
                throw new InvalidOperationException($"Столкновение с завалом (#) на клетке ({nr + 1}, {nc + 1})!");
            Row = nr;
            Col = nc;
        }
    }

    public class CodeChallengeService
    {
        public CodeChallengeInfo GetChallenge(int levelId, string levelTitle) => levelId switch
        {
            1 => new CodeChallengeInfo
            {
                LevelId = 1, LevelTitle = levelTitle, BonusScore = 20,
                ConceptLink = "Переведите игровую механику в полноценный метод: два вложенных цикла ищут минимум в правой части и меняют его с текущим элементом.",
                TaskDescription = "Напишите полное тело метода SelectionSort(int[] arr), сортирующего массив по возрастанию (без использования Array.Sort).",
                PrefixCode = "public static void SelectionSort(int[] arr)\r\n{",
                StarterTemplate = "    // Напишите полную реализацию сортировки выбором\r\n    ",
                SuffixCode = "}",
                ExampleSolution =
                    "    for (int i = 0; i < arr.Length - 1; i++)\r\n" +
                    "    {\r\n" +
                    "        int minIdx = i;\r\n" +
                    "        for (int j = i + 1; j < arr.Length; j++)\r\n" +
                    "        {\r\n" +
                    "            if (arr[j] < arr[minIdx]) minIdx = j;\r\n" +
                    "        }\r\n" +
                    "        int temp = arr[i];\r\n" +
                    "        arr[i] = arr[minIdx];\r\n" +
                    "        arr[minIdx] = temp;\r\n" +
                    "    }",
                HintText = "Внешний цикл i от 0 до arr.Length - 1, внутри minIdx = i, цикл j от i + 1 для поиска минимума, затем обмен arr[i] и arr[minIdx]."
            },
            2 => new CodeChallengeInfo
            {
                LevelId = 2, LevelTitle = levelTitle, BonusScore = 20,
                ConceptLink = "Переведите механику вставки слитка в полный C#-код: сохраняйте текущий элемент key, сдвигайте большие элементы вправо и вставляйте key.",
                TaskDescription = "Напишите полное тело метода InsertionSort(int[] arr) по возрастанию (без Array.Sort).",
                PrefixCode = "public static void InsertionSort(int[] arr)\r\n{",
                StarterTemplate = "    // Напишите полную реализацию сортировки вставками\r\n    ",
                SuffixCode = "}",
                ExampleSolution =
                    "    for (int i = 1; i < arr.Length; i++)\r\n" +
                    "    {\r\n" +
                    "        int key = arr[i];\r\n" +
                    "        int j = i - 1;\r\n" +
                    "        while (j >= 0 && arr[j] > key)\r\n" +
                    "        {\r\n" +
                    "            arr[j + 1] = arr[j];\r\n" +
                    "            j--;\r\n" +
                    "        }\r\n" +
                    "        arr[j + 1] = key;\r\n" +
                    "    }",
                HintText = "Цикл i от 1 до arr.Length - 1. Внутри: key = arr[i], j = i - 1, while (j >= 0 && arr[j] > key) сдвигает arr[j + 1] = arr[j]; j--; затем arr[j + 1] = key;"
            },
            3 => new CodeChallengeInfo
            {
                LevelId = 3, LevelTitle = levelTitle, BonusScore = 20,
                ConceptLink = "Реализуйте алгоритм бинарного поиска целиком: заведите границы left и right, на каждом шаге проверяйте середину mid.",
                TaskDescription = "Напишите метод BinarySearch(int[] arr, int target): верните индекс target или -1, если элемент не найден (без Array.BinarySearch).",
                PrefixCode = "public static int BinarySearch(int[] arr, int target)\r\n{",
                StarterTemplate = "    // Напишите полную реализацию бинарного поиска\r\n    return -1;",
                SuffixCode = "}",
                ExampleSolution =
                    "    int left = 0;\r\n" +
                    "    int right = arr.Length - 1;\r\n" +
                    "    while (left <= right)\r\n" +
                    "    {\r\n" +
                    "        int mid = (left + right) / 2;\r\n" +
                    "        if (arr[mid] == target) return mid;\r\n" +
                    "        if (target < arr[mid]) right = mid - 1;\r\n" +
                    "        else left = mid + 1;\r\n" +
                    "    }\r\n" +
                    "    return -1;",
                HintText = "left = 0, right = arr.Length - 1. Пока left <= right, берите mid = (left + right) / 2 и сужайте границы."
            },
            4 => new CodeChallengeInfo
            {
                LevelId = 4, LevelTitle = levelTitle, BonusScore = 20,
                ConceptLink = "Закрепите отличие LIFO и FIFO на реальных классах Stack<int> и Queue<int> из .NET.",
                TaskDescription = "Загрузите все элементы items в Stack<int> и Queue<int>, затем извлеките сначала всё из стека, потом из очереди, и верните массив результатов.",
                PrefixCode = "public static int[] BuildLifoAndFifo(int[] items)\r\n{",
                StarterTemplate = "    var stack = new Stack<int>();\r\n    var queue = new Queue<int>();\r\n    var result = new List<int>();\r\n    // Допишите погрузку и выгрузку\r\n    return result.ToArray();",
                SuffixCode = "}",
                ExampleSolution =
                    "    var stack = new Stack<int>();\r\n" +
                    "    var queue = new Queue<int>();\r\n" +
                    "    var result = new List<int>();\r\n" +
                    "    foreach (int x in items) { stack.Push(x); queue.Enqueue(x); }\r\n" +
                    "    while (stack.Count > 0) result.Add(stack.Pop());\r\n" +
                    "    while (queue.Count > 0) result.Add(queue.Dequeue());\r\n" +
                    "    return result.ToArray();",
                HintText = "В цикле сделайте stack.Push(x) и queue.Enqueue(x). Потом while (stack.Count > 0) result.Add(stack.Pop()); и то же для queue.Dequeue()."
            },
            5 => new CodeChallengeInfo
            {
                LevelId = 5, LevelTitle = levelTitle, BonusScore = 25,
                ConceptLink = "Реализуйте алгоритм Дейкстры целиком: выбор минимальной непосещённой вершины u и релаксация соседей v по матрице весов graph[u, v].",
                TaskDescription = "Напишите алгоритм Дейкстры: верните массив кратчайших расстояний dist[] от start до всех вершин (0 в graph[u,v] означает отсутствие ребра, недостижимые = int.MaxValue).",
                PrefixCode = "public static int[] Dijkstra(int[,] graph, int start)\r\n{",
                StarterTemplate = "    int n = graph.GetLength(0);\r\n    int[] dist = new int[n];\r\n    bool[] visited = new bool[n];\r\n    // Напишите инициализацию и основной цикл Дейкстры\r\n    return dist;",
                SuffixCode = "}",
                ExampleSolution =
                    "    int n = graph.GetLength(0);\r\n" +
                    "    int[] dist = new int[n];\r\n" +
                    "    bool[] visited = new bool[n];\r\n" +
                    "    for (int i = 0; i < n; i++) dist[i] = int.MaxValue;\r\n" +
                    "    dist[start] = 0;\r\n" +
                    "    for (int step = 0; step < n; step++)\r\n" +
                    "    {\r\n" +
                    "        int u = -1;\r\n" +
                    "        for (int i = 0; i < n; i++)\r\n" +
                    "            if (!visited[i] && (u == -1 || dist[i] < dist[u])) u = i;\r\n" +
                    "        if (u == -1 || dist[u] == int.MaxValue) break;\r\n" +
                    "        visited[u] = true;\r\n" +
                    "        for (int v = 0; v < n; v++)\r\n" +
                    "            if (graph[u, v] > 0 && dist[u] + graph[u, v] < dist[v])\r\n" +
                    "                dist[v] = dist[u] + graph[u, v];\r\n" +
                    "    }\r\n" +
                    "    return dist;",
                HintText = "Заполните dist значением int.MaxValue, dist[start] = 0. На каждом из n шагов найдите непосещённую u с минимальным dist[u] и обновите соседей."
            },
            _ => new CodeChallengeInfo
            {
                LevelId = 6, LevelTitle = levelTitle, BonusScore = 25,
                ConceptLink = "Управляйте вагонеткой настоящим C#-кодом! Доступны методы bot.MoveForward(), bot.TurnLeft(), bot.TurnRight() и циклы for.",
                TaskDescription = "Доведите вагонетку от S(1,1) до E(5,5) на карте 5x5 в обход стен (#). Вагонетка смотрит вправо.",
                PrefixCode = "public static void RunCart(CartBot bot)\r\n{",
                StarterTemplate = "    // Используйте bot.MoveForward(), bot.TurnLeft(), bot.TurnRight() и циклы for\r\n    ",
                SuffixCode = "}",
                ExampleSolution =
                    "    bot.MoveForward();\r\n" +
                    "    bot.TurnRight();\r\n" +
                    "    for (int i = 0; i < 2; i++) bot.MoveForward();\r\n" +
                    "    bot.TurnLeft();\r\n" +
                    "    for (int i = 0; i < 3; i++) bot.MoveForward();\r\n" +
                    "    bot.TurnRight();\r\n" +
                    "    for (int i = 0; i < 2; i++) bot.MoveForward();",
                HintText = "Путь: 1 вперёд -> направо -> 2 вперёд -> налево -> 3 вперёд -> направо -> 2 вперёд."
            }
        };

        public CodeCheckResult ValidateCode(int levelId, string userCode)
        {
            if (string.IsNullOrWhiteSpace(userCode))
                return new CodeCheckResult(false, "Поле кода пустое. Напишите реализацию на C#.");

            if (levelId <= 2 && (userCode.Contains("Array.Sort") || userCode.Contains("OrderBy")))
                return new CodeCheckResult(false, "Встроенную сортировку использовать нельзя — реализуйте алгоритм вручную.");
            if (levelId == 3 && (userCode.Contains("Array.BinarySearch") || userCode.Contains("Array.IndexOf")))
                return new CodeCheckResult(false, "Встроенный поиск использовать нельзя — реализуйте бинарный поиск вручную.");

            var info = GetChallenge(levelId, "");
            string source =
                "using System;\r\nusing System.Collections.Generic;\r\nusing AlgoQuest.Services;\r\n" +
                "public static class StudentSolution\r\n{\r\n" +
                info.PrefixCode + "\r\n" + userCode + "\r\n" + info.SuffixCode + "\r\n}";

            var method = CompileMethod(source, out string compileError);
            if (method == null) return new CodeCheckResult(false, compileError);

            try
            {
                return RunTests(levelId, method);
            }
            catch (TargetInvocationException ex)
            {
                return new CodeCheckResult(false, "Ошибка во время выполнения кода: " + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return new CodeCheckResult(false, "Ошибка выполнения: " + ex.Message);
            }
        }

        private static MethodInfo CompileMethod(string source, out string error)
        {
            var tree = CSharpSyntaxTree.ParseText(source);
            var needed = new[]
            {
                typeof(object).Assembly,
                typeof(Console).Assembly,
                typeof(Enumerable).Assembly,
                typeof(Stack<>).Assembly,
                typeof(CartBot).Assembly
            };

            var refs = AppDomain.CurrentDomain.GetAssemblies()
                .Concat(needed)
                .Where(a => !a.IsDynamic && !string.IsNullOrEmpty(a.Location))
                .Select(a => a.Location)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .Select(path => MetadataReference.CreateFromFile(path))
                .ToList();

            var compilation = CSharpCompilation.Create(
                "StudentCode_" + Guid.NewGuid().ToString("N"),
                new[] { tree }, refs,
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

            using var ms = new MemoryStream();
            var emit = compilation.Emit(ms);
            if (!emit.Success)
            {
                var firstErr = emit.Diagnostics.First(d => d.Severity == DiagnosticSeverity.Error);
                int line = firstErr.Location.GetLineSpan().StartLinePosition.Line - 3;
                error = $"Ошибка компиляции (строка {Math.Max(1, line)}): {firstErr.GetMessage()}";
                return null;
            }

            ms.Seek(0, SeekOrigin.Begin);
            var asm = Assembly.Load(ms.ToArray());
            error = null;
            return asm.GetType("StudentSolution")?.GetMethods(BindingFlags.Public | BindingFlags.Static).FirstOrDefault();
        }

        private static CodeCheckResult RunTests(int levelId, MethodInfo method)
        {
            switch (levelId)
            {
                case 1:
                case 2:
                    int[][] arrays = { new[] { 35, 12, 48, 7, 19, 25 }, new[] { 5, 1, 4, 2, 8 }, new[] { 10, -3, 0, 4 }, new[] { 42 } };
                    foreach (var src in arrays)
                    {
                        int[] actual = (int[])src.Clone();
                        int[] expected = (int[])src.Clone();
                        Array.Sort(expected);
                        method.Invoke(null, new object[] { actual });
                        if (!actual.SequenceEqual(expected))
                            return new CodeCheckResult(false, $"Тест [{string.Join(",", src)}]: ожидалось [{string.Join(",", expected)}], получено [{string.Join(",", actual)}].");
                    }
                    return new CodeCheckResult(true, "Все 4 теста сортировки пройдены! Ваш C#-код полностью рабочий.");

                case 3:
                    int[] sorted = { 4, 8, 15, 16, 23, 42, 55, 64 };
                    (int target, int exp)[] bTests = { (23, 4), (4, 0), (64, 7), (10, -1), (100, -1) };
                    foreach (var (t, exp) in bTests)
                    {
                        int actual = (int)method.Invoke(null, new object[] { sorted, t });
                        if (actual != exp)
                            return new CodeCheckResult(false, $"Тест target={t}: ожидался индекс {exp}, получено {actual}.");
                    }
                    return new CodeCheckResult(true, "Все 5 тестов бинарного поиска пройдены!");

                case 4:
                    int[][] sqInputs = { new[] { 10, 20, 30, 40 }, new[] { 5, 9 } };
                    foreach (var inp in sqInputs)
                    {
                        int[] actual = (int[])method.Invoke(null, new object[] { inp });
                        int[] expected = inp.Reverse().Concat(inp).ToArray();
                        if (actual == null || !actual.SequenceEqual(expected))
                            return new CodeCheckResult(false, $"Тест [{string.Join(",", inp)}]: ожидалось [{string.Join(",", expected)}], получено [{(actual == null ? "null" : string.Join(",", actual))}].");
                    }
                    return new CodeCheckResult(true, "Оба теста Stack и Queue (LIFO + FIFO) пройдены!");

                case 5:
                    int[,] g1 =
                    {
                        { 0, 4, 2, 0, 0 },
                        { 4, 0, 1, 5, 0 },
                        { 2, 1, 0, 8, 10 },
                        { 0, 5, 8, 0, 2 },
                        { 0, 0, 10, 2, 0 }
                    };
                    int[] d1 = (int[])method.Invoke(null, new object[] { g1, 0 });
                    int[] e1 = { 0, 3, 2, 8, 10 };
                    if (d1 == null || !d1.SequenceEqual(e1))
                        return new CodeCheckResult(false, $"Тест графа A-E: ожидалось [{string.Join(",", e1)}], получено [{(d1 == null ? "null" : string.Join(",", d1))}].");

                    int[,] g2 = { { 0, 1, 5, 0 }, { 1, 0, 2, 6 }, { 5, 2, 0, 1 }, { 0, 6, 1, 0 } };
                    int[] d2 = (int[])method.Invoke(null, new object[] { g2, 0 });
                    int[] e2 = { 0, 1, 3, 4 };
                    if (d2 == null || !d2.SequenceEqual(e2))
                        return new CodeCheckResult(false, $"Тест 2: ожидалось [{string.Join(",", e2)}], получено [{(d2 == null ? "null" : string.Join(",", d2))}].");

                    return new CodeCheckResult(true, "Оба теста алгоритма Дейкстры пройдены! Код полностью рабочий.");

                default:
                    var bot = new CartBot("S,.,#,.,.;.,.,#,.,.;.,.,.,.,.;#,.,#,.,.;.,.,.,.,E");
                    method.Invoke(null, new object[] { bot });
                    if (!bot.IsAtFinish)
                        return new CodeCheckResult(false, $"Вагонетка остановилась на клетке ({bot.Row + 1}, {bot.Col + 1}), не доехав до финиша E(5, 5).");
                    return new CodeCheckResult(true, $"Отлично! Вагонетка доехала до финиша E(5, 5) за {bot.Steps} команд!");
            }
        }
    }
}
