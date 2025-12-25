using System;

namespace Minesweeper
{
    /// <summary>
    /// Основной контроллер игры
    /// </summary>
    public class Game
    {
        private GameField gameField;
        private GameState currentState;
        public event EventHandler GameStateChanged;
        public event EventHandler FieldChanged;

        public GameState CurrentState => currentState;
        public GameField GameField => gameField;

        /// <summary>
        /// Инициализировать новую игру
        /// </summary>
        public void InitializeGame(int rows, int cols, int mineCount)
        {
            gameField = new GameField(rows, cols, mineCount);
            currentState = GameState.Playing;
        }

        /// <summary>
        /// Обработать левый клик (открытие ячейки)
        /// </summary>
        public void HandleLeftClick(int row, int col)
        {
            if (currentState != GameState.Playing)
                return;

            currentState = gameField.OpenCell(row, col);
            FieldChanged?.Invoke(this, EventArgs.Empty);
            GameStateChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Обработать правый клик (флаг)
        /// </summary>
        public void HandleRightClick(int row, int col)
        {
            if (currentState != GameState.Playing)
                return;

            gameField.ToggleFlag(row, col);
            FieldChanged?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Получить сообщение о состоянии
        /// </summary>
        public string GetGameMessage()
        {
            switch (currentState)
            {
                case GameState.Won:
                    return "🎉 Вы выиграли! Поздравляем!";
                case GameState.Lost:
                    return "💥 Вы попали на мину! Игра окончена.";
                default:
                    return $"Флагов: {gameField.FlagCount} из {gameField.MineCount}";
            }
        }
    }
}
