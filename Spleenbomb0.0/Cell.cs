using System;

namespace Minesweeper
{
    /// <summary>
    /// Представляет одну ячейку игрового поля
    /// </summary>
    public class Cell
    {
        // Свойства ячейки
        public bool IsMine { get; set; }
        public bool IsOpen { get; set; }
        public bool IsFlag { get; set; }
        public int NeighborMines { get; set; }

        /// <summary>
        /// Конструктор ячейки
        /// </summary>
        public Cell()
        {
            IsMine = false;
            IsOpen = false;
            IsFlag = false;
            NeighborMines = 0;
        }

        /// <summary>
        /// Открыть ячейку
        /// </summary>
        public void Open()
        {
            if (!IsFlag)
            {
                IsOpen = true;
            }
        }

        /// <summary>
        /// Установить/снять флаг
        /// </summary>
        public void ToggleFlag()
        {
            if (!IsOpen)
            {
                IsFlag = !IsFlag;
            }
        }

        /// <summary>
        /// Получить отображаемое значение ячейки
        /// </summary>
        public string GetDisplayValue()
        {
            if (!IsOpen && IsFlag)
                return "🚩";
            if (!IsOpen)
                return "";
            if (IsMine)
                return "💣";
            if (NeighborMines == 0)
                return "";
            return NeighborMines.ToString();
        }
    }
}
