using System;
using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public class BinarySearchEngine : BaseGameEngine
    {
        public int[] Array { get; private set; }
        public int TargetValue { get; private set; }
        public int Left { get; private set; }
        public int Right { get; private set; }
        public int LastMid { get; private set; }
        public bool WaitingCutDecision { get; private set; }
        public bool[] Revealed { get; private set; }

        public int ExpectedMid
        {
            get { return (Left + Right) / 2; }
        }

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            Array = ParseIntArray(levelInfo.InitialData);
            System.Array.Sort(Array);

            int parsedTarget;
            if (!int.TryParse(levelInfo.TargetValue, out parsedTarget))
            {
                parsedTarget = Array.Length > 0 ? Array[Array.Length / 2] : 0;
            }

            TargetValue = parsedTarget;
            Left = 0;
            Right = Array.Length - 1;
            LastMid = -1;
            WaitingCutDecision = false;
            Revealed = new bool[Array.Length];

            if (Array.Length == 0)
            {
                IsCompleted = true;
            }
        }

        public GameStepResult OpenChest(int index)
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (WaitingCutDecision)
            {
                return RegisterMistake("Сначала выберите, в какой половине продолжить поиск: левее или правее.");
            }

            if (index < Left || index > Right)
            {
                return RegisterMistake(string.Format(
                    "Ошибка: этот сундук уже отброшен. Активный диапазон от {0} до {1}.", Left + 1, Right + 1));
            }

            int mid = ExpectedMid;
            if (index != mid)
            {
                return RegisterMistake(string.Format(
                    "Ошибка: при бинарном поиске нужно проверять середину диапазона (позиция {0}).", mid + 1));
            }

            Revealed[mid] = true;
            LastMid = mid;

            if (Array[mid] == TargetValue)
            {
                return RegisterSuccess(true, string.Format(
                    "Победа! Сундук с весом {0} найден на позиции {1}!", TargetValue, mid + 1));
            }

            WaitingCutDecision = true;
            return RegisterSuccess(false, string.Format(
                "Открыт средний сундук (вес {0}). Нужно найти {1} — выберите, где искать дальше.",
                Array[mid], TargetValue));
        }

        public GameStepResult ChooseDirection(bool searchLeft)
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (!WaitingCutDecision)
            {
                return RegisterMistake("Сначала откройте средний сундук в текущем диапазоне.");
            }

            int midValue = Array[LastMid];
            bool shouldGoLeft = TargetValue < midValue;

            if (searchLeft != shouldGoLeft)
            {
                string hint = shouldGoLeft
                    ? string.Format("Ошибка: искомое значение {0} меньше {1}, поэтому искать нужно ЛЕВЕЕ.", TargetValue, midValue)
                    : string.Format("Ошибка: искомое значение {0} больше {1}, поэтому искать нужно ПРАВЕЕ.", TargetValue, midValue);
                return RegisterMistake(hint);
            }

            if (searchLeft)
            {
                Right = LastMid - 1;
            }
            else
            {
                Left = LastMid + 1;
            }

            WaitingCutDecision = false;

            if (Left > Right)
            {
                return RegisterMistake("Диапазон поиска пуст — такого элемента нет в массиве.");
            }

            return RegisterSuccess(false, string.Format(
                "Верно! Новый диапазон поиска: позиции с {0} по {1}. Откройте середину.", Left + 1, Right + 1));
        }

        public override string GetHint()
        {
            if (IsCompleted || IsGameOver)
            {
                return "Игра завершена.";
            }

            if (WaitingCutDecision)
            {
                return TargetValue < Array[LastMid]
                    ? string.Format("{0} < {1}, нажмите «Искать левее».", TargetValue, Array[LastMid])
                    : string.Format("{0} > {1}, нажмите «Искать правее».", TargetValue, Array[LastMid]);
            }

            return string.Format("Нажмите на средний сундук в диапазоне [{0}..{1}] — это позиция {2}.",
                Left + 1, Right + 1, ExpectedMid + 1);
        }
    }
}
