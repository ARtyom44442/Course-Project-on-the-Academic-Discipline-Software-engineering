using System;
using System.Collections.Generic;
using AlgoQuest.Models;

namespace AlgoQuest.GameEngines
{
    public enum CartCommandType
    {
        Forward,
        TurnLeft,
        TurnRight
    }

    public enum CartDirection
    {
        Up = 0,
        Right = 1,
        Down = 2,
        Left = 3
    }

    public class CartCommand
    {
        public CartCommandType Type { get; set; }
        public int RepeatCount { get; set; }

        public CartCommand(CartCommandType type, int repeatCount = 1)
        {
            Type = type;
            RepeatCount = Math.Max(1, Math.Min(4, repeatCount));
        }

        public override string ToString()
        {
            string name;
            switch (Type)
            {
                case CartCommandType.Forward:
                    name = "Вперёд";
                    break;
                case CartCommandType.TurnLeft:
                    name = "Поворот налево";
                    break;
                default:
                    name = "Поворот направо";
                    break;
            }

            return RepeatCount > 1
                ? string.Format("Цикл {0}×: {1}", RepeatCount, name)
                : name;
        }
    }

    public class CartRunnerEngine : BaseGameEngine
    {
        public char[,] Grid { get; private set; }
        public int Rows { get; private set; }
        public int Cols { get; private set; }

        public int StartRow { get; private set; }
        public int StartCol { get; private set; }
        public int CartRow { get; private set; }
        public int CartCol { get; private set; }
        public CartDirection Direction { get; private set; }

        public List<CartCommand> Program { get; private set; }
        public int CurrentCommandIndex { get; private set; }
        private int currentRepeatStep;

        protected override void OnInitialize(LevelInfo levelInfo)
        {
            Program = new List<CartCommand>();
            ParseGrid(levelInfo.InitialData);
            ResetCart();
        }

        private void ParseGrid(string data)
        {
            if (string.IsNullOrWhiteSpace(data))
            {
                data = "S,.,#,.,.;.,.,#,.,.;.,.,.,.,.;#,.,#,.,.;.,.,.,.,E";
            }

            string[] rowStrings = data.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            Rows = rowStrings.Length;
            Cols = rowStrings[0].Split(',').Length;
            Grid = new char[Rows, Cols];

            StartRow = 0;
            StartCol = 0;

            for (int r = 0; r < Rows; r++)
            {
                string[] cells = rowStrings[r].Split(',');
                for (int c = 0; c < Cols; c++)
                {
                    char cell = c < cells.Length && cells[c].Trim().Length > 0 ? cells[c].Trim()[0] : '.';
                    Grid[r, c] = cell;
                    if (cell == 'S')
                    {
                        StartRow = r;
                        StartCol = c;
                    }
                }
            }
        }

        public void AddCommand(CartCommandType type, int repeatCount = 1)
        {
            Program.Add(new CartCommand(type, repeatCount));
        }

        public void RemoveCommandAt(int index)
        {
            if (index >= 0 && index < Program.Count)
            {
                Program.RemoveAt(index);
            }
        }

        public void ClearProgram()
        {
            Program.Clear();
            ResetCart();
        }

        public void ResetCart()
        {
            CartRow = StartRow;
            CartCol = StartCol;
            Direction = CartDirection.Right;
            CurrentCommandIndex = 0;
            currentRepeatStep = 0;
        }

        public GameStepResult ExecuteNextStep()
        {
            if (IsCompleted || IsGameOver)
            {
                return new GameStepResult(false, IsCompleted, "Уровень уже завершен.", CurrentScore);
            }

            if (Program.Count == 0)
            {
                return RegisterMistake("Программа пуста. Добавьте команды движения в список.");
            }

            if (CurrentCommandIndex >= Program.Count)
            {
                ResetCart();
                return RegisterMistake("Команды закончились, но вагонетка не доехала до финиша (E).");
            }

            CartCommand cmd = Program[CurrentCommandIndex];
            string stepMessage;

            if (cmd.Type == CartCommandType.TurnLeft)
            {
                Direction = (CartDirection)(((int)Direction + 3) % 4);
                stepMessage = "Поворот налево.";
            }
            else if (cmd.Type == CartCommandType.TurnRight)
            {
                Direction = (CartDirection)(((int)Direction + 1) % 4);
                stepMessage = "Поворот направо.";
            }
            else
            {
                int nextRow = CartRow;
                int nextCol = CartCol;

                switch (Direction)
                {
                    case CartDirection.Up:
                        nextRow--;
                        break;
                    case CartDirection.Right:
                        nextCol++;
                        break;
                    case CartDirection.Down:
                        nextRow++;
                        break;
                    case CartDirection.Left:
                        nextCol--;
                        break;
                }

                if (nextRow < 0 || nextRow >= Rows || nextCol < 0 || nextCol >= Cols)
                {
                    ResetCart();
                    return RegisterMistake("Столкновение со стеной: вагонетка вышла за границы поля 5×5!");
                }

                if (Grid[nextRow, nextCol] == '#')
                {
                    ResetCart();
                    return RegisterMistake("Авария: вагонетка врезалась в завал (#)!");
                }

                CartRow = nextRow;
                CartCol = nextCol;
                stepMessage = string.Format("Шаг вперёд -> ({0}, {1}).", CartRow + 1, CartCol + 1);

                if (Grid[CartRow, CartCol] == 'E')
                {
                    return RegisterSuccess(true, "Отлично! Вагонетка успешно прибыла на станцию (E)!");
                }
            }

            currentRepeatStep++;
            if (currentRepeatStep >= cmd.RepeatCount)
            {
                currentRepeatStep = 0;
                CurrentCommandIndex++;
            }

            if (CurrentCommandIndex >= Program.Count)
            {
                ResetCart();
                return RegisterMistake("Программа выполнена полностью, но вагонетка не достигла клетки E.");
            }

            return RegisterSuccess(false, stepMessage);
        }

        public override string GetHint()
        {
            return "Проложите маршрут по свободным клеткам (.): двигайтесь вниз и вправо в обход препятствий (#) к клетке E. Для повторяющихся шагов используйте повтор 2×–3×.";
        }
    }
}
