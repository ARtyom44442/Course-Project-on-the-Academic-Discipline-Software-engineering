using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Xml.Serialization;
using AlgoQuest.Models;

namespace AlgoQuest.Services
{
    public class DataStorageService
    {
        private static readonly XmlSerializer ProfilesSerializer =
            new XmlSerializer(typeof(List<UserProfile>), new XmlRootAttribute("UserProfiles"));

        private static readonly XmlSerializer LevelsSerializer =
            new XmlSerializer(typeof(List<LevelInfo>), new XmlRootAttribute("Levels"));

        public string DataDirectoryPath { get; }
        public string ProfilesFilePath { get; }
        public string LevelsFilePath { get; }

        public DataStorageService() : this(AppDomain.CurrentDomain.BaseDirectory) { }

        public DataStorageService(string baseDirectory)
        {
            if (string.IsNullOrWhiteSpace(baseDirectory)) baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            DataDirectoryPath = Path.Combine(baseDirectory, "Data");
            EnsureDataDirectoryExists();
            ProfilesFilePath = Path.Combine(DataDirectoryPath, "profiles.xml");
            LevelsFilePath = Path.Combine(DataDirectoryPath, "levels.xml");
        }

        private void EnsureDataDirectoryExists()
        {
            if (!Directory.Exists(DataDirectoryPath)) Directory.CreateDirectory(DataDirectoryPath);
        }

        public List<UserProfile> LoadProfiles()
        {
            EnsureDataDirectoryExists();
            if (!File.Exists(ProfilesFilePath)) return new List<UserProfile>();

            try
            {
                using var stream = new FileStream(ProfilesFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                if (stream.Length == 0) return new List<UserProfile>();
                return ProfilesSerializer.Deserialize(stream) as List<UserProfile> ?? new List<UserProfile>();
            }
            catch (InvalidOperationException)
            {
                return new List<UserProfile>();
            }
        }

        public void SaveProfiles(List<UserProfile> profiles)
        {
            if (profiles == null) throw new ArgumentNullException(nameof(profiles));
            EnsureDataDirectoryExists();

            foreach (var profile in profiles) profile.RecalculateTotalScore();

            string tempPath = ProfilesFilePath + ".tmp";
            using (var writer = new StreamWriter(tempPath, false, Encoding.UTF8))
                ProfilesSerializer.Serialize(writer, profiles);

            if (File.Exists(ProfilesFilePath)) File.Delete(ProfilesFilePath);
            File.Move(tempPath, ProfilesFilePath);
        }

        public UserProfile GetOrCreateProfile(string playerName)
        {
            string name = string.IsNullOrWhiteSpace(playerName) ? "Игрок" : playerName.Trim();
            var profiles = LoadProfiles();
            var existing = profiles.FirstOrDefault(p => string.Equals(p.PlayerName, name, StringComparison.OrdinalIgnoreCase));
            if (existing != null) return existing;

            var created = new UserProfile(name);
            profiles.Add(created);
            SaveProfiles(profiles);
            return created;
        }

        public void SaveOrUpdateProfile(UserProfile profile)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            profile.RecalculateTotalScore();
            var profiles = LoadProfiles();
            int index = profiles.FindIndex(p => string.Equals(p.PlayerName, profile.PlayerName, StringComparison.OrdinalIgnoreCase));
            if (index >= 0) profiles[index] = profile;
            else profiles.Add(profile);
            SaveProfiles(profiles);
        }

        public List<LevelInfo> LoadLevels()
        {
            EnsureDataDirectoryExists();
            if (File.Exists(LevelsFilePath))
            {
                try
                {
                    using var stream = new FileStream(LevelsFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                    var levels = LevelsSerializer.Deserialize(stream) as List<LevelInfo>;
                    bool isValidCatalog = levels != null && levels.Count == 6 &&
                        levels.Any(l => l.Id == 5 && l.Category == LevelCategories.Graphs);
                    if (isValidCatalog) return levels.OrderBy(l => l.Id).ToList();
                }
                catch (InvalidOperationException) { }
            }

            var defaultLevels = SeedData();
            SaveLevels(defaultLevels);
            return defaultLevels;
        }

        public void SaveLevels(List<LevelInfo> levels)
        {
            if (levels == null) throw new ArgumentNullException(nameof(levels));
            EnsureDataDirectoryExists();
            using var writer = new StreamWriter(LevelsFilePath, false, Encoding.UTF8);
            LevelsSerializer.Serialize(writer, levels);
        }

        public List<LevelInfo> SeedData() => new List<LevelInfo>
        {
            new LevelInfo
            {
                Id = 1, Title = "Сортировка выбором (Selection Sort)", Category = LevelCategories.Sorting,
                ShortGoal = "На каждом шаге находите минимальный груз в оставшейся части и ставьте его на текущую позицию.",
                TheoryText = "ПРИНЦИП РАБОТЫ:\nНа i-м шаге алгоритм ищет минимальный элемент в неотсортированной части и меняет его местами с элементом на позиции i.\n\nОЦЕНКА СЛОЖНОСТИ:\n• Время: O(n²) во всех случаях, обменов не более O(n).\n• Память: O(1).\n\nПРАВИЛА: Выберите самый легкий груз среди оставшихся справа.",
                InitialData = "35,12,48,7,19,25", MaxScore = 100
            },
            new LevelInfo
            {
                Id = 2, Title = "Сортировка вставками (Insertion Sort)", Category = LevelCategories.Sorting,
                ShortGoal = "Берите следующий слиток и вставляйте его на нужное место в уже отсортированную часть.",
                TheoryText = "ПРИНЦИП РАБОТЫ:\nАлгоритм поочередно берет элементы начиная со второго и вставляет каждый в отсортированную левую часть, сдвигая большие элементы вправо.\n\nОЦЕНКА СЛОЖНОСТИ:\n• Худший/средний случай: O(n²), лучший: O(n).\n• Память: O(1).\n\nПРАВИЛА: Укажите позицию в левой части, куда нужно вставить выделенный слиток.",
                InitialData = "29,10,14,37,13,5", MaxScore = 100
            },
            new LevelInfo
            {
                Id = 3, Title = "Бинарный поиск (Binary Search)", Category = LevelCategories.Search,
                ShortGoal = "Найдите закрытый сундук весом 23 кг за минимальное число проверок.",
                TheoryText = "ПРИНЦИП РАБОТЫ:\nРаботает на отсортированном массиве. Проверяется средний элемент диапазона [left; right]. Неподходящая половина отбрасывается.\n\nОЦЕНКА СЛОЖНОСТИ:\n• Худший/средний случай: O(log n), лучший: O(1).\n• Память: O(1).\n\nПРАВИЛА: Открывайте сундук строго в центре диапазона и выбирайте направление поиска.",
                InitialData = "4,8,15,16,23,42,55,64", TargetValue = "23", MaxScore = 120
            },
            new LevelInfo
            {
                Id = 4, Title = "Стек и Очередь (LIFO / FIFO)", Category = LevelCategories.DataStructures,
                ShortGoal = "Выполните погрузку и разгрузку трюма по правилам стека (LIFO) и очереди (FIFO).",
                TheoryText = "ПРИНЦИП РАБОТЫ:\n• Стек (LIFO): последним пришел — первым вышел (Push/Pop).\n• Очередь (FIFO): первым пришел — первым вышел (Enqueue/Dequeue).\n\nОЦЕНКА СЛОЖНОСТИ:\n• Операции добавления и извлечения: O(1), память: O(n).\n\nПРАВИЛА: Загрузите контейнеры и выгрузите их по правилам текущего этапа.",
                InitialData = "10,20,30,40", TargetValue = "40,30,20,10", MaxScore = 120
            },
            new LevelInfo
            {
                Id = 5, Title = "Алгоритм Дейкстры (Dijkstra)", Category = LevelCategories.Graphs,
                ShortGoal = "Найдите кратчайший путь от вершины A до вершины E во взвешенном графе.",
                TheoryText = "ПРИНЦИП РАБОТЫ:\nНа каждом шаге выбирается непосещенная вершина u с минимальным расстоянием dist[u]. Для каждого соседа v проверяется условие релаксации: dist[u] + weight(u, v) < dist[v].\n\nОЦЕНКА СЛОЖНОСТИ:\n• С линейным поиском минимума: O(V²).\n• С приоритетной очередью: O((V + E) log V).\n\nПРАВИЛА: Выбирайте ближайшую вершину, затем проверяйте обновление расстояний до её соседей.",
                InitialData = "A-B:4,A-C:2,B-C:1,B-D:5,C-D:8,C-E:10,D-E:2", TargetValue = "E", MaxScore = 140
            },
            new LevelInfo
            {
                Id = 6, Title = "Автопилот вагонетки", Category = LevelCategories.Executor,
                ShortGoal = "Составьте программу команд для проезда от S до E по сетке 5x5.",
                TheoryText = "ПРИНЦИП РАБОТЫ:\nИсполнитель выполняет последовательность команд по сетке 5x5. Повторяющиеся шаги объединяются циклом.\n\nОЦЕНКА СЛОЖНОСТИ:\n• Выполнение k команд: O(k).\n\nОБОЗНАЧЕНИЯ: S — старт, E — финиш, . — путь, # — препятствие.",
                InitialData = "S,.,#,.,.;.,.,#,.,.;.,.,.,.,.;#,.,#,.,.;.,.,.,.,E", MaxScore = 150
            }
        };

        public void ExportCertificate(UserProfile profile, string filePath)
        {
            if (profile == null) throw new ArgumentNullException(nameof(profile));
            if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentException("Путь пуст.", nameof(filePath));

            string dir = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

            var levels = LoadLevels();
            string content = string.Equals(Path.GetExtension(filePath), ".txt", StringComparison.OrdinalIgnoreCase)
                ? BuildTextCertificate(profile, levels)
                : BuildHtmlCertificate(profile, levels);

            File.WriteAllText(filePath, content, Encoding.UTF8);
        }

        private string BuildHtmlCertificate(UserProfile profile, List<LevelInfo> levels)
        {
            int completed = 0;
            int maxScore = levels.Sum(l => l.MaxScore);
            var rows = new StringBuilder();

            foreach (var level in levels)
            {
                var r = profile.GetLevelResult(level.Id);
                bool ok = r != null && r.IsCompleted;
                if (ok) completed++;

                string badge = ok
                    ? (r.IsCodeCompleted ? "<span class='ok'>Суть + Код</span>" : "<span class='ok'>Пройден</span>")
                    : "<span class='no'>Не пройден</span>";
                string time = ok && r.BestTimeSeconds > 0 ? $"{r.BestTimeSeconds} сек." : "—";

                rows.AppendLine($"<tr><td>{level.Id}</td><td><b>{WebUtility.HtmlEncode(level.Title)}</b><br><small>{WebUtility.HtmlEncode(level.Category)}</small></td><td>{badge}</td><td class='num'>{(r?.BestScore ?? 0)} / {level.MaxScore}</td><td class='num'>{time}</td></tr>");
            }

            int percent = levels.Count > 0 ? (int)Math.Round(completed * 100.0 / levels.Count) : 0;
            string grade = CalculateGrade(completed, levels.Count, profile.TotalScore, maxScore);

            return $@"<!DOCTYPE html>
<html lang='ru'><head><meta charset='UTF-8'><title>Сертификат — AlgoQuest</title>
<style>
body{{font-family:'Segoe UI',Arial,sans-serif;background:#f3f5f9;padding:30px;color:#1f2937}}
.cert{{max-width:820px;margin:auto;background:#fff;border:2px solid #1e3a8a;border-radius:10px;padding:30px}}
h1{{margin:0;color:#1e3a8a;text-align:center}} .sub{{text-align:center;color:#6b7280;margin-bottom:20px}}
.cards{{display:flex;gap:12px;margin-bottom:18px;flex-wrap:wrap}}
.card{{flex:1;min-width:160px;background:#f8fafc;border:1px solid #e2e8f0;border-radius:8px;padding:12px}}
.card small{{color:#64748b;display:block}} .card b{{font-size:18px}}
table{{width:100%;border-collapse:collapse;margin:18px 0}} th,td{{border-bottom:1px solid #e5e7eb;padding:10px;text-align:left}}
th{{background:#eff6ff;color:#1e3a8a}} td.num{{text-align:right}}
.ok{{background:#dcfce7;color:#166534;padding:3px 9px;border-radius:99px;font-size:12px;font-weight:600}}
.no{{background:#fee2e2;color:#991b1b;padding:3px 9px;border-radius:99px;font-size:12px;font-weight:600}}
.foot{{display:flex;justify-content:space-between;color:#6b7280;font-size:13px;padding-top:12px}}
</style></head><body><div class='cert'>
<h1>СЕРТИФИКАТ УСПЕВАЕМОСТИ</h1><div class='sub'>Тренажер алгоритмов и структур данных</div>
<div class='cards'>
<div class='card'><small>Студент</small><b>{WebUtility.HtmlEncode(profile.PlayerName)}</b></div>
<div class='card'><small>Общий счет</small><b>{profile.TotalScore} / {maxScore}</b></div>
<div class='card'><small>Прогресс</small><b>{completed} из {levels.Count} ({percent}%)</b></div>
<div class='card'><small>Оценка</small><b>{WebUtility.HtmlEncode(grade)}</b></div>
</div>
<table><thead><tr><th>№</th><th>Уровень</th><th>Статус</th><th style='text-align:right'>Счет</th><th style='text-align:right'>Время</th></tr></thead>
<tbody>{rows}</tbody></table>
<div class='foot'><span>Дата: {DateTime.Now:dd.MM.yyyy HH:mm}</span><span>Подпись преподавателя: ________________</span></div>
</div></body></html>";
        }

        private string BuildTextCertificate(UserProfile profile, List<LevelInfo> levels)
        {
            int completed = 0;
            int maxScore = levels.Sum(l => l.MaxScore);
            var sb = new StringBuilder();
            sb.AppendLine("СЕРТИФИКАТ УСПЕВАЕМОСТИ СТУДЕНТА");
            sb.AppendLine($"Студент: {profile.PlayerName} | Дата: {DateTime.Now:dd.MM.yyyy HH:mm} | Счет: {profile.TotalScore}/{maxScore}");
            sb.AppendLine("---------------------------------------------------------------");

            foreach (var level in levels)
            {
                var r = profile.GetLevelResult(level.Id);
                bool ok = r != null && r.IsCompleted;
                if (ok) completed++;
                string status = ok ? (r.IsCodeCompleted ? "Суть + Код" : "Пройден") : "Не пройден";
                string time = ok && r.BestTimeSeconds > 0 ? $"{r.BestTimeSeconds} сек." : "—";
                sb.AppendLine($"{level.Id}. {level.Title} [{level.Category}] -> {status}, {(r?.BestScore ?? 0)}/{level.MaxScore}, {time}");
            }

            sb.AppendLine("---------------------------------------------------------------");
            sb.AppendLine($"Пройдено: {completed}/{levels.Count} | Оценка: {CalculateGrade(completed, levels.Count, profile.TotalScore, maxScore)}");
            return sb.ToString();
        }

        private static string CalculateGrade(int completed, int total, int score, int maxScore)
        {
            if (total == 0 || completed == 0) return "Не аттестован";
            double cr = (double)completed / total;
            double sr = maxScore > 0 ? (double)score / maxScore : 0;
            if (cr >= 1.0 && sr >= 0.85) return "Отлично (5)";
            if (cr >= 0.8 && sr >= 0.65) return "Хорошо (4)";
            return cr >= 0.5 ? "Удовлетворительно (3)" : "В процессе";
        }
    }
}
