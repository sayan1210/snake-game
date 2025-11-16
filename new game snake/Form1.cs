using System;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    /// <summary>
    /// Main form containing the game logic and UI
    /// </summary>
    public partial class Form1 : Form
    {
        private Snake? snake;
        private Food? food;
        private System.Windows.Forms.Timer? gameTimer;
        private int score = 0;
        private int highScore = 0;
        private bool isGameRunning = false;
        private bool isPaused = false;

        public Form1()
        {
            InitializeComponent();
            InitializeGame();
        }

        /// <summary>
        /// Initializes the game components
        /// </summary>
        private void InitializeGame()
        {
            // Load high score (in a real app, you'd load from a file)
            highScoreLabel.Text = $"High Score: {highScore}";

            // Initialize timer
            gameTimer = new System.Windows.Forms.Timer();
            gameTimer.Interval = Settings.GameSpeed;
            gameTimer.Tick += GameTimer_Tick;

            // Set default speed
            speedComboBox.SelectedIndex = 1; // Medium
        }

        /// <summary>
        /// Starts a new game
        /// </summary>
        private void StartGame()
        {
            // Reset game state
            score = 0;
            isGameRunning = true;
            isPaused = false;
            gameOverLabel.Visible = false;

            // Create new snake and food
            snake = new Snake();
            food = new Food();
            food.SpawnRandom(snake.Body);

            // Update UI
            scoreLabel.Text = $"Score: {score}";
            startButton.Text = "Restart Game";
            startButton.Enabled = false;

            // Start timer
            gameTimer!.Interval = Settings.GameSpeed;
            gameTimer.Start();

            // Focus on form to receive keyboard input
            this.Focus();
        }

        /// <summary>
        /// Stops the game
        /// </summary>
        private void StopGame()
        {
            isGameRunning = false;
            gameTimer?.Stop();

            // Update high score
            if (score > highScore)
            {
                highScore = score;
                highScoreLabel.Text = $"High Score: {highScore}";
            }

            // Show game over message
            gameOverLabel.Text = $"GAME OVER!\nFinal Score: {score}";
            gameOverLabel.Location = new Point(
                (gamePanel.Width - gameOverLabel.Width) / 2 + 12,
                (gamePanel.Height - gameOverLabel.Height) / 2 + 50
            );
            gameOverLabel.Visible = true;

            startButton.Text = "Start Game";
            startButton.Enabled = true;
        }

        /// <summary>
        /// Game loop - called by timer
        /// </summary>
        private void GameTimer_Tick(object? sender, EventArgs e)
        {
            if (!isGameRunning || isPaused || snake == null || food == null)
                return;

            // Move snake
            snake.MoveAndShrink();

            // Check collisions
            if (snake.CheckWallCollision() || snake.CheckSelfCollision())
            {
                StopGame();
                return;
            }

            // Check if snake ate food
            if (snake.CheckFoodCollision(food.Position))
            {
                // Grow snake
                snake.MoveAndGrow();
                score += 10;
                scoreLabel.Text = $"Score: {score}";

                // Spawn new food
                food.SpawnRandom(snake.Body);
            }

            // Redraw game
            gamePanel.Invalidate();
        }

        /// <summary>
        /// Handles the Paint event for the game panel
        /// </summary>
        private void GamePanel_Paint(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Clear background
            g.Clear(Settings.BackgroundColor);

            // Draw grid (optional, for visual reference)
            DrawGrid(g);

            // Draw food
            if (food != null)
            {
                food.Draw(g);
            }

            // Draw snake
            if (snake != null)
            {
                snake.Draw(g);
            }
        }

        /// <summary>
        /// Draws a grid on the game panel
        /// </summary>
        private void DrawGrid(Graphics g)
        {
            Pen gridPen = new Pen(Settings.GridColor, 1);

            // Draw vertical lines
            for (int x = 0; x <= Settings.GameWidth; x++)
            {
                g.DrawLine(gridPen,
                    x * Settings.CellSize, 0,
                    x * Settings.CellSize, Settings.GameHeight * Settings.CellSize);
            }

            // Draw horizontal lines
            for (int y = 0; y <= Settings.GameHeight; y++)
            {
                g.DrawLine(gridPen,
                    0, y * Settings.CellSize,
                    Settings.GameWidth * Settings.CellSize, y * Settings.CellSize);
            }
        }

        /// <summary>
        /// Handles keyboard input
        /// </summary>
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            if (!isGameRunning || snake == null)
                return;

            // Handle pause
            if (e.KeyCode == Keys.Space)
            {
                isPaused = !isPaused;
                if (isPaused)
                {
                    gameOverLabel.Text = "PAUSED\nPress SPACE to resume";
                    gameOverLabel.ForeColor = Color.Yellow;
                    gameOverLabel.Location = new Point(
                        (gamePanel.Width - gameOverLabel.Width) / 2 + 12,
                        (gamePanel.Height - gameOverLabel.Height) / 2 + 50
                    );
                    gameOverLabel.Visible = true;
                }
                else
                {
                    gameOverLabel.Visible = false;
                }
                return;
            }

            // Handle movement (only if not paused)
            if (!isPaused)
            {
                switch (e.KeyCode)
                {
                    case Keys.Up:
                        snake.NextDirection = Direction.Up;
                        break;
                    case Keys.Down:
                        snake.NextDirection = Direction.Down;
                        break;
                    case Keys.Left:
                        snake.NextDirection = Direction.Left;
                        break;
                    case Keys.Right:
                        snake.NextDirection = Direction.Right;
                        break;
                }
            }
        }

        /// <summary>
        /// Handles the Start/Restart button click
        /// </summary>
        private void StartButton_Click(object? sender, EventArgs e)
        {
            StartGame();
        }

        /// <summary>
        /// Handles speed selection change
        /// </summary>
        private void SpeedComboBox_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (speedComboBox.SelectedIndex == 0) // Easy
            {
                Settings.GameSpeed = Settings.SpeedEasy;
            }
            else if (speedComboBox.SelectedIndex == 1) // Medium
            {
                Settings.GameSpeed = Settings.SpeedMedium;
            }
            else if (speedComboBox.SelectedIndex == 2) // Hard
            {
                Settings.GameSpeed = Settings.SpeedHard;
            }

            // Update timer if game is running
            if (gameTimer != null && isGameRunning)
            {
                gameTimer.Interval = Settings.GameSpeed;
            }
        }
    }
}

