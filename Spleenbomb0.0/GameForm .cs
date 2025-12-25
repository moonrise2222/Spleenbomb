using System;
using System.Windows.Forms;
using System.Drawing;

namespace Minesweeper
{
    public partial class GameForm : Form
    {
        private Game game;
        private Button[,] buttonGrid;
        private int rows;
        private int cols;
        private int cellSize = 30;
        private Label statusLabel;
        private Label timerLabel;
        private Timer gameTimer;
        private int elapsedSeconds = 0;

        public GameForm(int rows, int cols, int mineCount)
        {

            this.rows = rows;
            this.cols = cols;
            InitializeComponent();
            SetupGame(rows, cols, mineCount);
        }

        private void InitializeComponent()
        {
            this.AutoScaleMode = AutoScaleMode.Font;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void SetupGame(int rows, int cols, int mineCount)
        {
            // Темная тема формы
            this.BackColor = Color.FromArgb(30, 30, 35);  // Темно-серый фон
            this.ForeColor = Color.White;

            // Инициализировать игру
            game = new Game();
            game.InitializeGame(rows, cols, mineCount);
            game.GameStateChanged += Game_GameStateChanged;
            game.FieldChanged += Game_FieldChanged;

            // Размер формы
            int formWidth = cols * cellSize + 60;
            int formHeight = rows * cellSize + 180;
            this.Size = new Size(formWidth, formHeight);
            this.Text = "🎮 Сапер";

            CreateInfoPanel();    // Информационная панель
            CreateButtonGrid();   // Сетка кнопок
            

            // Таймер
            gameTimer = new Timer();
            gameTimer.Interval = 1000;
            gameTimer.Tick += GameTimer_Tick;
            gameTimer.Start();
        }

        private void CreateInfoPanel()
        {
            Panel infoPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(45, 45, 50)
            };

            statusLabel = new Label
            {
                Text = game.GetGameMessage(),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.FromArgb(0, 255, 200),
                Location = new Point(15, 10)
            };

            timerLabel = new Label
            {
                Text = "⏱ Время: 0с",
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.LightGray,
                Location = new Point(15, 40)
            };

            Button restartButton = new Button
            {
                Text = "Новая игра",
                AutoSize = false,
                Size = new Size(110, 40),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 122, 204),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            restartButton.FlatAppearance.BorderSize = 0;
            restartButton.Click += RestartButton_Click;
            // ВАЖНО: позиция после добавления панели на форму
            infoPanel.Controls.Add(statusLabel);
            infoPanel.Controls.Add(timerLabel);
            infoPanel.Controls.Add(restartButton);
            this.Controls.Add(infoPanel);

            // центрируем кнопку по правому краю панели
            restartButton.Location = new Point(
                infoPanel.Width - restartButton.Width - 15,
                (infoPanel.Height - restartButton.Height) / 2
            );
            infoPanel.Resize += (s, e) =>
            {
                restartButton.Location = new Point(
                    infoPanel.Width - restartButton.Width - 15,
                    (infoPanel.Height - restartButton.Height) / 2
                );
            };
        }


        private void RestartButton_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            this.Close();
            GameForm newGame = new GameForm(rows, cols, game.GameField.MineCount);
            newGame.Show();
        }


        private void CreateButtonGrid()
        {
            Panel gridPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(25, 25, 30),
                Padding = new Padding(15) // одинаковый отступ внутри
            };

            buttonGrid = new Button[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Button btn = new Button
                    {
                        Width = cellSize,
                        Height = cellSize,
                        Left = j * cellSize,
                        Top = i * cellSize,
                        Font = new Font("Segoe UI", 9, FontStyle.Bold),
                        BackColor = Color.FromArgb(70, 70, 75),
                        ForeColor = Color.White,
                        FlatStyle = FlatStyle.Flat
                    };
                    btn.FlatAppearance.BorderSize = 1;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 95);

                    int r = i, c = j;
                    btn.MouseDown += (s, e) =>
                    {
                        if (e.Button == MouseButtons.Left) game.HandleLeftClick(r, c);
                        else if (e.Button == MouseButtons.Right) game.HandleRightClick(r, c);
                    };

                    buttonGrid[i, j] = btn;
                    gridPanel.Controls.Add(btn);
                }
            }

            // центрируем сетку в панели
            gridPanel.Resize += (s, e) =>
            {
                int totalWidth = cols * cellSize;
                int totalHeight = rows * cellSize;
                int offsetX = Math.Max((gridPanel.ClientSize.Width - totalWidth) / 2, 0);
                int offsetY = Math.Max((gridPanel.ClientSize.Height - totalHeight) / 2, 0);

                for (int i = 0; i < rows; i++)
                    for (int j = 0; j < cols; j++)
                    {
                        buttonGrid[i, j].Left = offsetX + j * cellSize;
                        buttonGrid[i, j].Top = offsetY + i * cellSize;
                    }
            };

            this.Controls.Add(gridPanel);
        }


        private void Game_FieldChanged(object sender, EventArgs e)
        {
            UpdateButtonGrid();
        }

        private void Game_GameStateChanged(object sender, EventArgs e)
        {
            statusLabel.Text = game.GetGameMessage();
            if (game.CurrentState != GameState.Playing)
            {
                gameTimer.Stop();
                DisableAllButtons();
            }
        }

        private void UpdateButtonGrid()
        {
            Cell[,] field = game.GameField.GetField();

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Cell cell = field[i, j];
                    Button btn = buttonGrid[i, j];
                    string displayValue = cell.GetDisplayValue();

                    btn.Text = displayValue;
                    UpdateButtonAppearance(btn, i, j);  // Новый метод для цветов
                }
            }
        }

        private void UpdateButtonAppearance(Button btn, int row, int col)
        {
            Cell cell = game.GameField.GetCell(row, col);
            if (cell == null) return;

            if (cell.IsOpen)
            {
                // Открытая ячейка
                btn.BackColor = Color.FromArgb(50, 50, 55);
                btn.ForeColor = Color.Cyan;
                btn.FlatAppearance.BorderColor = Color.FromArgb(70, 70, 75);

                if (cell.IsMine)
                {
                    btn.BackColor = Color.FromArgb(200, 50, 50);  // Красная мина
                    btn.ForeColor = Color.White;
                }
            }
            else if (cell.IsFlag)
            {
                // Флаг
                btn.BackColor = Color.FromArgb(255, 165, 0);   // Оранжевый флаг
                btn.ForeColor = Color.Black;
                btn.Text = "🚩";
            }
            else
            {
                // Закрытая ячейка
                btn.BackColor = Color.FromArgb(70, 70, 75);
                btn.ForeColor = Color.White;
            }
        }


        private void GameTimer_Tick(object sender, EventArgs e)
        {
            elapsedSeconds++;
            timerLabel.Text = $"Время: {elapsedSeconds}s";
        }

        private void DisableAllButtons()
        {
            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    buttonGrid[i, j].Enabled = false;
                }
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            if (gameTimer != null)
                gameTimer.Stop();
        }
    }
}
