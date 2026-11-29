using System;
using System.Collections.Generic;
using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public abstract class BaseGameEngine : IGameEngine
    {
        public const int DefaultMaxLives = 3;
        protected const int MistakePenalty = 25;

        public LevelInfo LevelInfo { get; protected set; }
        public int MistakesCount { get; protected set; }
        public int LivesLeft { get; protected set; }
        public int MaxLives { get; protected set; }
        public int CurrentScore { get; protected set; }
        public bool IsCompleted { get; protected set; }
        public bool IsGameOver { get; protected set; }

        public virtual void Initialize(LevelInfo levelInfo)
        {
            if (levelInfo == null)
            {
                throw new ArgumentNullException("levelInfo");
            }

            LevelInfo = levelInfo;
            MaxLives = DefaultMaxLives;
            LivesLeft = DefaultMaxLives;
            MistakesCount = 0;
            CurrentScore = levelInfo.MaxScore > 0 ? levelInfo.MaxScore : 100;
            IsCompleted = false;
            IsGameOver = false;

            OnInitialize(levelInfo);
        }

        protected abstract void OnInitialize(LevelInfo levelInfo);

        public abstract string GetHint();

        protected GameStepResult RegisterMistake(string reason)
        {
            MistakesCount++;
            LivesLeft = Math.Max(0, LivesLeft - 1);
            CurrentScore = Math.Max(10, CurrentScore - MistakePenalty);

            if (LivesLeft <= 0)
            {
                IsGameOver = true;
                CurrentScore = 0;
                return new GameStepResult(false, false, reason + " Закончились жизни! Попробуйте уровень заново.", CurrentScore);
            }

            return new GameStepResult(false, false, reason, CurrentScore);
        }

        protected GameStepResult RegisterSuccess(bool completed, string message)
        {
            if (completed)
            {
                IsCompleted = true;
            }

            return new GameStepResult(true, completed, message, CurrentScore);
        }

        protected static int[] ParseIntArray(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                return new int[0];
            }

            string[] parts = data.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<int>();
            foreach (string part in parts)
            {
                int value;
                if (int.TryParse(part.Trim(), out value))
                {
                    list.Add(value);
                }
            }

            return list.ToArray();
        }
    }
}
