using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public class InsertionSortEngine : BaseGameEngine
    {
        public int[] Array { get; private set; }
        public int CurrentIndex { get; private set; }

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            Array = ParseIntArray(levelInfo.InitialData);
            CurrentIndex = 1;

            if (Array.Length <= 1)
            {
                IsCompleted = true;
            }
        }

        public GameStepResult InsertAt(int targetIndex)
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (targetIndex < 0 || targetIndex > CurrentIndex)
            {
                return RegisterMistake("Ошибка: укажите позицию в отсортированной части (до текущего элемента включительно).");
            }

            int currentValue = Array[CurrentIndex];
            int expectedIndex = FindExpectedInsertIndex(CurrentIndex);

            if (targetIndex != expectedIndex)
            {
                return RegisterMistake(string.Format(
                    "Ошибка: позиция {0} не подходит для слитка {1}. Элементы слева должны быть меньше или равны ему, а справа — больше.",
                    targetIndex + 1, currentValue));
            }

            for (int i = CurrentIndex; i > targetIndex; i--)
            {
                Array[i] = Array[i - 1];
            }

            Array[targetIndex] = currentValue;
            CurrentIndex++;

            if (CurrentIndex >= Array.Length)
            {
                return RegisterSuccess(true, string.Format(
                    "Верно! Слиток {0} вставлен на место. Сортировка вставками завершена!", currentValue));
            }

            return RegisterSuccess(false, string.Format(
                "Верно! Слиток {0} вставлен на позицию {1}. Теперь вставьте следующий слиток ({2}).",
                currentValue, targetIndex + 1, Array[CurrentIndex]));
        }

        private int FindExpectedInsertIndex(int elementIndex)
        {
            int value = Array[elementIndex];
            int pos = 0;
            while (pos < elementIndex && Array[pos] <= value)
            {
                pos++;
            }

            return pos;
        }

        public override string GetHint()
        {
            if (IsCompleted || IsGameOver || CurrentIndex >= Array.Length)
            {
                return "Игра завершена.";
            }

            int value = Array[CurrentIndex];
            int expected = FindExpectedInsertIndex(CurrentIndex);
            return string.Format("Слиток {0} нужно вставить на позицию {1} (нажмите на соответствующую ячейку).", value, expected + 1);
        }
    }
}
