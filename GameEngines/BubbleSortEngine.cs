using System;
using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public class BubbleSortEngine : BaseGameEngine
    {
        public int[] Array { get; private set; }
        public int PassIndex { get; private set; }
        public int CompareIndex { get; private set; }
        public bool SwappedInPass { get; private set; }

        public int SortedBoundary
        {
            get { return Array != null ? Array.Length - PassIndex : 0; }
        }

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            Array = ParseIntArray(levelInfo.InitialData);
            PassIndex = 0;
            CompareIndex = 0;
            SwappedInPass = false;

            if (Array.Length <= 1)
            {
                IsCompleted = true;
            }
        }

        public GameStepResult PerformStep(bool swap)
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            int left = Array[CompareIndex];
            int right = Array[CompareIndex + 1];
            bool shouldSwap = left > right;

            if (swap != shouldSwap)
            {
                string reason = shouldSwap
                    ? string.Format("Ошибка: {0} > {1}, поэтому соседние элементы нужно поменять местами.", left, right)
                    : string.Format("Ошибка: {0} <= {1}, элементы уже стоят в правильном порядке.", left, right);
                return RegisterMistake(reason);
            }

            string actionMessage;
            if (swap)
            {
                Array[CompareIndex] = right;
                Array[CompareIndex + 1] = left;
                SwappedInPass = true;
                actionMessage = string.Format("Верно! Поменяли местами {0} и {1}.", left, right);
            }
            else
            {
                actionMessage = string.Format("Верно! Пара {0} и {1} оставлена без изменений.", left, right);
            }

            CompareIndex++;

            int lastCompareInPass = Array.Length - 1 - PassIndex;
            if (CompareIndex >= lastCompareInPass)
            {
                if (!SwappedInPass || PassIndex >= Array.Length - 2)
                {
                    return RegisterSuccess(true, actionMessage + " Массив полностью отсортирован!");
                }

                PassIndex++;
                CompareIndex = 0;
                SwappedInPass = false;
                actionMessage += string.Format(" Проход {0} завершен, переходим к следующему.", PassIndex);
            }

            return RegisterSuccess(false, actionMessage);
        }

        public override string GetHint()
        {
            if (IsCompleted || IsGameOver || Array.Length < 2)
            {
                return "Игра завершена.";
            }

            int left = Array[CompareIndex];
            int right = Array[CompareIndex + 1];
            if (left > right)
            {
                return string.Format("Сравните {0} и {1}: левый элемент больше, нажмите «Поменять местами».", left, right);
            }

            return string.Format("Сравните {0} и {1}: порядок верный, нажмите «Оставить».", left, right);
        }
    }
}
