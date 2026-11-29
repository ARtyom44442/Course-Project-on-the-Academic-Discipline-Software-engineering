using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using AlgoQuest.Models;
using AlgoQuest.Services;

namespace AlgoQuest.WinForms
{
    public class StatsReportForm : Form
    {
        public StatsReportForm(DataStorageService storage, UserProfile profile, List<LevelInfo> levels)
        {
            Text = "Статистика и сертификат";
            ClientSize = new Size(760, 450);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = UiStyle.Background;
            Font = new Font("Segoe UI", 10f);

            var grid = new DataGridView
            {
                Location = new Point(20, 56), Size = new Size(720, 320),
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White
            };
            grid.Columns.Add("Id", "№");
            grid.Columns.Add("Title", "Уровень");
            grid.Columns.Add("Category", "Категория");
            grid.Columns.Add("Status", "Статус");
            grid.Columns.Add("Score", "Счёт");
            grid.Columns.Add("Time", "Время");
            grid.Columns["Id"].FillWeight = 18;
            grid.Columns["Title"].FillWeight = 95;

            foreach (var level in levels)
            {
                var r = profile.GetLevelResult(level.Id);
                bool ok = r != null && r.IsCompleted;
                string status = ok ? (r.IsCodeCompleted ? "Суть + Код" : "Только суть") : "Не пройден";
                string score = $"{r?.BestScore ?? 0} / {level.MaxScore}";
                string time = ok && r.BestTimeSeconds > 0 ? $"{r.BestTimeSeconds} сек." : "—";
                grid.Rows.Add(level.Id, level.Title, level.Category, status, score, time);
            }

            var btnExport = UiStyle.MakeBtn("Экспорт сертификата (HTML / TXT)", new Point(20, 392), new Size(290, 40), UiStyle.Success, Color.White);
            btnExport.Click += (s, e) =>
            {
                using var dlg = new SaveFileDialog { Filter = "HTML-сертификат (*.html)|*.html|Текстовый отчёт (*.txt)|*.txt", FileName = "Сертификат_" + profile.PlayerName };
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    storage.ExportCertificate(profile, dlg.FileName);
                    MessageBox.Show("Сертификат сохранён:\n" + dlg.FileName, "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };

            var btnClose = UiStyle.MakeBtn("Закрыть", new Point(590, 392), new Size(150, 40), UiStyle.Neutral, UiStyle.TextDark);
            btnClose.Click += (s, e) => Close();

            Controls.AddRange(new Control[]
            {
                UiStyle.MakeLbl($"Студент: {profile.PlayerName}   |   Общий счёт: {profile.TotalScore}   |   Пройдено: {profile.CompletedLevelsCount}/{levels.Count}",
                    new Point(20, 16), new Size(720, 28), new Font("Segoe UI", 12f, FontStyle.Bold)),
                grid, btnExport, btnClose
            });
        }
    }
}
