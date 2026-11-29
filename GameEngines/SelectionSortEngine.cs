using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public class SelectionSortEngine : BaseGameEngine
    {
        public int[] Array { get; private set; }
        public int CurrentPosition { get; private set; }

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            Array = ParseIntArray(levelInfo.InitialData);
            CurrentPosition = 0;

            if (Array.Length <= 1)
            {
                IsCompleted = true;
            }
        }

        public GameStepResult SelectElement(int selectedIndex)
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (selectedIndex < CurrentPosition || selectedIndex >= Array.Length)
            {
                return RegisterMistake("Ошибка: выбирать нужно элемент из неотсортированной (правой) части.");
            }

            int minValue = FindMinValueFrom(CurrentPosition);
            if (Array[selectedIndex] != minValue)
            {
                return RegisterMistake(string.Format(
                    "Ошибка: {0} — не минимальный элемент. Ищите самый маленький груз начиная с позиции {1}.",
                    Array[selectedIndex], CurrentPosition + 1));
            }

            int chosenValue = Array[selectedIndex];
            int currentValue = Array[CurrentPosition];
            Array[selectedIndex] = currentValue;
            Array[CurrentPosition] = chosenValue;

            CurrentPosition++;

            if (CurrentPosition >= Array.Length - 1)
            {
                return RegisterSuccess(true, string.Format(
                    "Верно! Поставили минимум {0} на место. Массив полностью отсортирован!", chosenValue));
            }

            return RegisterSuccess(false, string.Format(
                "Верно! Минимальный элемент {0} поставлен на позицию {1}.", chosenValue, CurrentPosition));
        }

        private int FindMinValueFrom(int startIndex)
        {
            int min = Array[startIndex];
            for (int i = startIndex + 1; i < Array.Length; i++)
            {
                if (Array[i] < min)
                {
                    min = Array[i];
                }
            }

            return min;
        }

        public override string GetHint()
        {
            if (IsCompleted || IsGameOver || Array.Length < 2)
            {
                return "Игра завершена.";
            }

            int min = FindMinValueFrom(CurrentPosition);
            return string.Format("Найдите и нажмите на груз с минимальным весом ({0}) среди оставшихся.", min);
        }
    }
}
