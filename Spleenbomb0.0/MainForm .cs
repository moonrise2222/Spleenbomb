using System;
using System.Drawing;
using System.Windows.Forms;

namespace Minesweeper
{
    public partial class MainForm : Form
    {
        private int selectedRows = 9;
        private int selectedCols = 9;
        private int selectedMines = 10;
        private int openGameCount = 0;

        public MainForm()
        {
            InitializeComponent();
            SetupUI();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // MainForm
            
            this.ClientSize = new System.Drawing.Size(1355, 548);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Сапер - Выбор сложности";
            this.ResumeLayout(false);

        }

        private void SetupUI()
        {
            // Фон градиент
            this.BackColor = Color.FromArgb(45, 45, 48);
            this.BackgroundImageLayout = ImageLayout.Stretch;

            // Заголовок с тенью
            Label titleLabel = new Label()
            {
                Text = "💣 САПЕР 💣",
                Location = new Point(80, 30),
                Size = new Size(240, 50),
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.LimeGreen,
                TextAlign = ContentAlignment.MiddleCenter
            };
            this.Controls.Add(titleLabel);

            // Панель с выбором сложности (карточки)
            Panel difficultyPanel = new Panel()
            {
                Location = new Point(50, 100),
                Size = new Size(300, 200),
                BackColor = Color.FromArgb(60, 60, 60),
                BorderStyle = BorderStyle.FixedSingle
            };
            this.Controls.Add(difficultyPanel);

            // Карточки сложности
            CreateDifficultyCard(difficultyPanel, "Легко", "9×9", "10 мин", Color.LimeGreen, 20, 20, 9, 9, 10);
            CreateDifficultyCard(difficultyPanel, "Средне", "16×16", "40 мин", Color.Orange, 20, 70, 16, 16, 40);
            CreateDifficultyCard(difficultyPanel, "Сложно", "30×16", "99 мин", Color.Red, 20, 120, 30, 16, 99);

            // Кнопка Играть
            Button playButton = new Button()
            {
                Text = "🚀 НАЧАТЬ ИГРУ",
                Location = new Point(100, 320),
                Size = new Size(200, 50),
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                BackColor = Color.LimeGreen,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            playButton.FlatAppearance.BorderSize = 0;
            playButton.Click += PlayButton_Click;
            this.Controls.Add(playButton);
        }

        private void CreateDifficultyCard(Panel parent, string name, string size, string mines, Color color, int x, int y, int rows, int cols, int mineCount)
        {
            RadioButton radio = new RadioButton()
            {
                Text = "",
                Location = new Point(10, 10),
                Size = new Size(20, 20),
                Tag = (rows, cols, mineCount)
            };

            Label nameLabel = new Label()
            {
                Text = name,
                Location = new Point(40, 5),
                Size = new Size(80, 25),
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = color
            };

            Label sizeLabel = new Label()
            {
                Text = size,
                Location = new Point(40, 28),
                Size = new Size(80, 20),
                ForeColor = Color.White
            };

            Label minesLabel = new Label()
            {
                Text = mines,
                Location = new Point(140, 20),
                Size = new Size(60, 25),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.Gold
            };

            Panel card = new Panel()
            {
                Location = new Point(x, y),
                Size = new Size(260, 50),
                BackColor = Color.FromArgb(70, 70, 70)
            };

            card.Controls.Add(radio);
            card.Controls.Add(nameLabel);
            card.Controls.Add(sizeLabel);
            card.Controls.Add(minesLabel);

            radio.CheckedChanged += (s, e) =>
            {
                if (radio.Checked)
                {
                    selectedRows = rows;
                    selectedCols = cols;
                    selectedMines = mineCount;
                    card.BackColor = color;
                }
                else
                {
                    card.BackColor = Color.FromArgb(70, 70, 70);
                }
            };

            parent.Controls.Add(card);
        }


        private void PlayButton_Click(object sender, EventArgs e)
        {
            GameForm gameForm = new GameForm(selectedRows, selectedCols, selectedMines);
            gameForm.FormClosed += (s, formArgs) =>  // ← Используем formArgs, не e
            {
                openGameCount--;
                this.Text = $"Сапер - Открытых игр: {openGameCount}";
            };
            gameForm.Show();
            openGameCount++;
            this.Text = $"Сапер - Открытых игр: {openGameCount}";
        }
    }
}
