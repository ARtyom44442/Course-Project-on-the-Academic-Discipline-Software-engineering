using System;
using System.Xml.Serialization;

namespace AlgoQuest.Models
{
    [Serializable]
    [XmlRoot("LevelInfo")]
    public class LevelInfo
    {
        [XmlElement("Id")] public int Id { get; set; }
        [XmlElement("Title")] public string Title { get; set; } = string.Empty;
        [XmlElement("Category")] public string Category { get; set; } = string.Empty;
        [XmlElement("ShortGoal")] public string ShortGoal { get; set; } = string.Empty;
        [XmlElement("TheoryText")] public string TheoryText { get; set; } = string.Empty;
        [XmlElement("InitialData")] public string InitialData { get; set; } = string.Empty;
        [XmlElement("TargetValue")] public string TargetValue { get; set; } = string.Empty;
        [XmlElement("MaxScore")] public int MaxScore { get; set; } = 100;
    }
}
