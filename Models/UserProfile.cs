using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Serialization;

namespace AlgoQuest.Models
{
    [Serializable]
    [XmlRoot("UserProfile")]
    public class UserProfile
    {
        [XmlElement("PlayerName")] public string PlayerName { get; set; } = string.Empty;
        [XmlElement("TotalScore")] public int TotalScore { get; set; }
        [XmlElement("CreatedAt")] public DateTime CreatedAt { get; set; } = DateTime.Now;

        [XmlArray("LevelResults")]
        [XmlArrayItem("LevelResult")]
        public List<LevelResult> LevelResults { get; set; } = new List<LevelResult>();

        [XmlIgnore]
        public int CompletedLevelsCount => LevelResults?.Count(r => r.IsCompleted) ?? 0;

        public UserProfile() { }

        public UserProfile(string playerName)
        {
            PlayerName = string.IsNullOrWhiteSpace(playerName) ? "Игрок" : playerName.Trim();
        }

        public LevelResult GetLevelResult(int levelId) =>
            LevelResults?.FirstOrDefault(r => r.LevelId == levelId);

        public void RecordLevelAttempt(int levelId, string levelTitle, int score, int timeSeconds, bool isCompleted)
        {
            LevelResults ??= new List<LevelResult>();
            var existing = GetLevelResult(levelId);
            if (existing == null)
            {
                existing = new LevelResult(levelId, levelTitle);
                LevelResults.Add(existing);
            }
            else if (!string.IsNullOrWhiteSpace(levelTitle))
            {
                existing.LevelTitle = levelTitle;
            }

            if (score > existing.BestScore) existing.BestScore = score;

            if (isCompleted)
            {
                int normalizedTime = Math.Max(1, timeSeconds);
                if (!existing.IsCompleted || existing.BestTimeSeconds <= 0 || normalizedTime < existing.BestTimeSeconds)
                    existing.BestTimeSeconds = normalizedTime;
                existing.IsCompleted = true;
            }

            RecalculateTotalScore();
        }

        public void MarkCodeCompleted(int levelId, string levelTitle, int bonusScore)
        {
            LevelResults ??= new List<LevelResult>();
            var existing = GetLevelResult(levelId);
            if (existing == null)
            {
                existing = new LevelResult(levelId, levelTitle);
                LevelResults.Add(existing);
            }

            if (!existing.IsCodeCompleted)
            {
                existing.IsCodeCompleted = true;
                if (bonusScore > 0) existing.BestScore += bonusScore;
            }

            RecalculateTotalScore();
        }

        public void RecalculateTotalScore() =>
            TotalScore = LevelResults?.Sum(r => r.BestScore) ?? 0;
    }
}
