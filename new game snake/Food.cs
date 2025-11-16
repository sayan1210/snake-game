using System.Drawing;

namespace SnakeGame
{
    /// <summary>
    /// Represents the food that the snake can eat
    /// </summary>
    public class Food
    {
        public Point Position { get; private set; }

        /// <summary>
        /// Creates a new food at a random position
        /// </summary>
        public Food()
        {
            SpawnRandom();
        }

        /// <summary>
        /// Spawns food at a random position on the grid
        /// </summary>
        public void SpawnRandom()
        {
            Random random = new Random();
            Position = new Point(
                random.Next(0, Settings.GameWidth),
                random.Next(0, Settings.GameHeight)
            );
        }

        /// <summary>
        /// Spawns food at a random position, avoiding the snake's body
        /// </summary>
        public void SpawnRandom(List<Point> snakeBody)
        {
            Random random = new Random();
            Point newPosition;

            // Keep trying until we find a position not occupied by the snake
            do
            {
                newPosition = new Point(
                    random.Next(0, Settings.GameWidth),
                    random.Next(0, Settings.GameHeight)
                );
            } while (snakeBody.Contains(newPosition));

            Position = newPosition;
        }

        /// <summary>
        /// Draws the food on the graphics surface
        /// </summary>
        public void Draw(Graphics g)
        {
            Rectangle rect = new Rectangle(
                Position.X * Settings.CellSize,
                Position.Y * Settings.CellSize,
                Settings.CellSize,
                Settings.CellSize
            );

            g.FillEllipse(new SolidBrush(Settings.FoodColor), rect);
            g.DrawEllipse(new Pen(Color.DarkRed, 2), rect);
        }
    }
}

