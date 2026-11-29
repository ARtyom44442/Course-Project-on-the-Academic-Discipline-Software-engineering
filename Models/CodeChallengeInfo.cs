namespace AlgoQuest.Models
{
    public class CodeChallengeInfo
    {
        public int LevelId { get; set; }
        public string LevelTitle { get; set; }
        public string ConceptLink { get; set; }
        public string TaskDescription { get; set; }
        public string PrefixCode { get; set; }
        public string SuffixCode { get; set; }
        public string StarterTemplate { get; set; }
        public string ExampleSolution { get; set; }
        public string HintText { get; set; }
        public int BonusScore { get; set; }
    }

    public class CodeCheckResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }

        public CodeCheckResult(bool isValid, string message)
        {
            IsValid = isValid;
            Message = message;
        }
    }
}
