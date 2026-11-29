using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public interface IGameEngine
    {
        LevelInfo LevelInfo { get; }
        int MistakesCount { get; }
        int LivesLeft { get; }
        int MaxLives { get; }
        int CurrentScore { get; }
        bool IsCompleted { get; }
        bool IsGameOver { get; }

        void Initialize(LevelInfo levelInfo);
        string GetHint();
    }
}
