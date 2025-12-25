using System;
using System.Collections.Generic;

namespace Minesweeper
{

    /// Управляет состоянием и логикой игрового поля
  
    public class GameField
    {
        private Cell[,] field;
        private int rows;
        private int cols;
        private int mineCount;
        private int flagCount;
        private int openCellCount;
        private Random random = new Random();
        private bool firstClick = true;

        public int Rows => rows;
        public int Cols => cols;
        public int MineCount => mineCount;
        public int FlagCount => flagCount;
        public int SafeCellCount => rows * cols - mineCount;

     
        /// Конструктор игрового поля
 
        public GameField(int rows, int cols, int mineCount)
        {
            this.rows = rows;
            this.cols = cols;
            this.mineCount = mineCount;
            this.flagCount = 0;
            this.openCellCount = 0;

            InitializeField();
        }

    
        /// Инициализировать пустое поле
     
        private void InitializeField()
        {
            field = new Cell[rows, cols];
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    field[i, j] = new Cell();  // Все IsMine = false
                }
            }
        }

      
        /// Получить ячейку по координатам
      
        public Cell GetCell(int row, int col)
        {
            if (row >= 0 && row < rows && col >= 0 && col < cols)
                return field[row, col];
            return null;
        }

      
        /// Разместить мины на поле (кроме указанной ячейки)
     
        private void PlaceMines(int safeRow, int safeCol)
        {
            int placedMines = 0;
            while (placedMines < mineCount)
            {
                int row = random.Next(rows);
                int col = random.Next(cols); 

                // Не размещаем мину на месте первого клика и если она уже есть
                if ((row == safeRow && col == safeCol) || field[row, col].IsMine)
                    continue;

                field[row, col].IsMine = true;
                placedMines++;
            }

            // Вычислить соседние мины для всех ячеек
            CalculateNeighborMines();
        }

    
        /// Вычислить количество мин рядом с каждой ячейкой
   
        private void CalculateNeighborMines()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (!field[i, j].IsMine)
                    {
                        field[i, j].NeighborMines = CountNeighborMines(i, j);
                    }
                }
            }
        }

   
        /// Подсчитать соседние мины
    
        private int CountNeighborMines(int row, int col)
        {
            int count = 0;
            for (int i = row - 1; i <= row + 1; i++) // 3x3 область вокруг ячейки
            {
                for (int j = col - 1; j <= col + 1; j++)
                {
                    if (i >= 0 && i < rows && j >= 0 && j < cols && field[i, j].IsMine) // Если сосед — мина
                        count++;
                }
            }
            return count;
        }

     
        /// Получить соседние ячейки
    
        private List<(int, int)> GetNeighbors(int row, int col)
        {
            var neighbors = new List<(int, int)>();
            for (int i = row - 1; i <= row + 1; i++)
            {
                for (int j = col - 1; j <= col + 1; j++)
                {
                    if (i >= 0 && i < rows && j >= 0 && j < cols && !(i == row && j == col))
                        neighbors.Add((i, j));
                }
            }
            return neighbors;
        }

   
        /// Открыть ячейку (левый клик)
     
        public GameState OpenCell(int row, int col)
        {
            if (firstClick)
            {
                PlaceMines(row, col);
                firstClick = false;
            }

            Cell cell = GetCell(row, col);
            if (cell == null || cell.IsOpen || cell.IsFlag)
                return GameState.Playing;

            // Проигрыш - клик по мине
            if (cell.IsMine)
            {
                cell.Open();
                RevealAllMines();
                return GameState.Lost;
            }

            // Открыть ячейку и распространить, если нет соседних мин
            OpenCellRecursive(row, col);

            // Проверить победу
            if (IsWon())
                return GameState.Won;

            return GameState.Playing;
        }

      
        /// Рекурсивное открытие ячеек (BFS для пустых областей)
     
        private void OpenCellRecursive(int row, int col)
        {
            Cell cell = GetCell(row, col);
            if (cell == null || cell.IsOpen)
                return;

            cell.Open();
            openCellCount++;

            // Если нет соседних мин, открыть соседей
            if (cell.NeighborMines == 0)
            {
                var neighbors = GetNeighbors(row, col);
                foreach (var (nRow, nCol) in neighbors)
                {
                    OpenCellRecursive(nRow, nCol);
                }
            }
        }

      
        /// Установить флаг (правый клик)
      
        public void ToggleFlag(int row, int col)
        {
            Cell cell = GetCell(row, col);
            if (cell == null || cell.IsOpen)
                return;

            if (cell.IsFlag)
                flagCount--;
            else
                flagCount++;

            cell.ToggleFlag();
        }

   
        /// Показать все мины (при проигрыше)
    
        private void RevealAllMines()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (field[i, j].IsMine)
                        field[i, j].Open();
                }
            }
        }

   
        /// Проверить победу
    
        private bool IsWon()
        {
            return openCellCount == SafeCellCount;
        }

     
        /// Получить все ячейки поля
   
        public Cell[,] GetField()
        {
            return field;
        }
    }
}
