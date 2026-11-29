using System;
using System.Xml.Serialization;

namespace AlgoQuest.Models
{
    [Serializable]
    public class LevelResult
    {
        [XmlElement("LevelId")] public int LevelId { get; set; }
        [XmlElement("LevelTitle")] public string LevelTitle { get; set; } = string.Empty;
        [XmlElement("IsCompleted")] public bool IsCompleted { get; set; }
        [XmlElement("BestScore")] public int BestScore { get; set; }
        [XmlElement("BestTimeSeconds")] public int BestTimeSeconds { get; set; }
        [XmlElement("IsCodeCompleted")] public bool IsCodeCompleted { get; set; }

        public LevelResult() { }

        public LevelResult(int levelId, string levelTitle)
        {
            LevelId = levelId;
            LevelTitle = levelTitle ?? string.Empty;
        }
    }
}
