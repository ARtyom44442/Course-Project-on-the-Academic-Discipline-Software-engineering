using System.Collections.Generic;
using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public enum DataStructureMode
    {
        Stack,
        Queue
    }

    public class StackQueueEngine : BaseGameEngine
    {
        private int[] initialItems;

        public DataStructureMode CurrentMode { get; private set; }
        public bool IsLoadingPhase { get; private set; }
        public List<int> Incoming { get; private set; }
        public List<int> Storage { get; private set; }
        public List<int> Unloaded { get; private set; }

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            initialItems = ParseIntArray(levelInfo.InitialData);
            if (initialItems.Length == 0)
            {
                initialItems = new[] { 10, 20, 30, 40 };
            }

            StartStage(DataStructureMode.Stack);
        }

        private void StartStage(DataStructureMode mode)
        {
            CurrentMode = mode;
            IsLoadingPhase = true;
            Incoming = new List<int>(initialItems);
            Storage = new List<int>();
            Unloaded = new List<int>();
        }

        public GameStepResult LoadNext()
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (!IsLoadingPhase || Incoming.Count == 0)
            {
                return RegisterMistake("Все контейнеры уже загружены. Теперь выберите следующий контейнер для выгрузки.");
            }

            int item = Incoming[0];
            Incoming.RemoveAt(0);
            Storage.Add(item);

            if (Incoming.Count == 0)
            {
                IsLoadingPhase = false;
                string modeName = CurrentMode == DataStructureMode.Stack ? "Стек (LIFO)" : "Очередь (FIFO)";
                return RegisterSuccess(false, string.Format(
                    "Контейнер {0} загружен. Погрузка завершена! Теперь выгрузите контейнеры по правилу: {1}.",
                    item, modeName));
            }

            return RegisterSuccess(false, string.Format("Контейнер {0} загружен в трюм.", item));
        }

        public GameStepResult UnloadFromStorage(int storageIndex)
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (IsLoadingPhase)
            {
                return RegisterMistake("Сначала завершите погрузку всех контейнеров в трюм.");
            }

            if (storageIndex < 0 || storageIndex >= Storage.Count)
            {
                return RegisterMistake("Некорректный выбор контейнера.");
            }

            int expectedIndex = CurrentMode == DataStructureMode.Stack ? Storage.Count - 1 : 0;
            if (storageIndex != expectedIndex)
            {
                string ruleError = CurrentMode == DataStructureMode.Stack
                    ? "Ошибка (LIFO): в стеке первым выходит ПОСЛЕДНИЙ загруженный (верхний) контейнер!"
                    : "Ошибка (FIFO): в очереди первым выходит ПЕРВЫЙ загруженный (нижний) контейнер!";
                return RegisterMistake(ruleError);
            }

            int value = Storage[storageIndex];
            Storage.RemoveAt(storageIndex);
            Unloaded.Add(value);

            if (Storage.Count == 0)
            {
                if (CurrentMode == DataStructureMode.Stack)
                {
                    StartStage(DataStructureMode.Queue);
                    return RegisterSuccess(false, string.Format(
                        "Верно! Выгружен {0}. Этап 1 (Стек LIFO) пройден! Переходим ко 2-му этапу: Очередь (FIFO).", value));
                }

                return RegisterSuccess(true, string.Format(
                    "Верно! Выгружен {0}. Оба этапа (Стек LIFO и Очередь FIFO) успешно пройдены!", value));
            }

            return RegisterSuccess(false, string.Format("Верно! Выгружен контейнер {0}.", value));
        }

        public override string GetHint()
        {
            if (IsCompleted || IsGameOver)
            {
                return "Игра завершена.";
            }

            if (IsLoadingPhase)
            {
                return "Нажмите кнопку «Загрузить контейнер», чтобы переместить груз в трюм.";
            }

            if (CurrentMode == DataStructureMode.Stack)
            {
                return string.Format("Стек (LIFO): выберите верхний/последний контейнер ({0}).", Storage[Storage.Count - 1]);
            }

            return string.Format("Очередь (FIFO): выберите первый загруженный контейнер ({0}).", Storage[0]);
        }
    }
}
