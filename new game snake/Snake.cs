using System.Drawing;

namespace SnakeGame
{
    /// <summary>
    /// Represents the snake in the game
    /// </summary>
    public class Snake
    {
        public List<Point> Body { get; private set; }
        public Direction CurrentDirection { get; private set; }
        public Direction NextDirection { get; set; }

        /// <summary>
        /// Initializes a new snake at the center of the game area
        /// </summary>
        public Snake()
        {
            Body = new List<Point>
            {
                new Point(Settings.GameWidth / 2, Settings.GameHeight / 2),
                new Point(Settings.GameWidth / 2 - 1, Settings.GameHeight / 2),
                new Point(Settings.GameWidth / 2 - 2, Settings.GameHeight / 2)
            };
            CurrentDirection = Direction.Right;
            NextDirection = Direction.Right;
        }

        /// <summary>
        /// Moves the snake one step in the current direction
        /// </summary>
        public void Move()
        {
            // Update direction (prevent reversing into itself)
            if (CanChangeDirection())
            {
                CurrentDirection = NextDirection;
            }

            // Calculate new head position
            Point newHead = GetNewHeadPosition();

            // Add new head
            Body.Insert(0, newHead);
        }

        /// <summary>
        /// Moves the snake and removes the tail (normal movement)
        /// </summary>
        public void MoveAndShrink()
        {
            Move();
            Body.RemoveAt(Body.Count - 1);
        }

        /// <summary>
        /// Moves the snake without removing the tail (when eating food)
        /// </summary>
        public void MoveAndGrow()
        {
            Move();
        }

        /// <summary>
        /// Gets the new head position based on current direction
        /// </summary>
        private Point GetNewHeadPosition()
        {
            Point head = Body[0];

            return CurrentDirection switch
            {
                Direction.Up => new Point(head.X, head.Y - 1),
                Direction.Down => new Point(head.X, head.Y + 1),
                Direction.Left => new Point(head.X - 1, head.Y),
                Direction.Right => new Point(head.X + 1, head.Y),
                _ => head
            };
        }

        /// <summary>
        /// Checks if the direction can be changed (prevents reversing)
        /// </summary>
        private bool CanChangeDirection()
        {
            return (CurrentDirection == Direction.Up && NextDirection != Direction.Down) ||
                   (CurrentDirection == Direction.Down && NextDirection != Direction.Up) ||
                   (CurrentDirection == Direction.Left && NextDirection != Direction.Right) ||
                   (CurrentDirection == Direction.Right && NextDirection != Direction.Left);
        }

        /// <summary>
        /// Checks if the snake has collided with itself
        /// </summary>
        public bool CheckSelfCollision()
        {
            Point head = Body[0];
            for (int i = 1; i < Body.Count; i++)
            {
                if (Body[i] == head)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Checks if the snake has collided with the walls
        /// </summary>
        public bool CheckWallCollision()
        {
            Point head = Body[0];
            return head.X < 0 || head.X >= Settings.GameWidth ||
                   head.Y < 0 || head.Y >= Settings.GameHeight;
        }

        /// <summary>
        /// Checks if the snake's head is at the food position
        /// </summary>
        public bool CheckFoodCollision(Point foodPosition)
        {
            return Body[0] == foodPosition;
        }

        /// <summary>
        /// Draws the snake on the graphics surface
        /// </summary>
        public void Draw(Graphics g)
        {
            for (int i = 0; i < Body.Count; i++)
            {
                Rectangle rect = new Rectangle(
                    Body[i].X * Settings.CellSize,
                    Body[i].Y * Settings.CellSize,
                    Settings.CellSize,
                    Settings.CellSize
                );

                // Draw head with different color
                if (i == 0)
                {
                    g.FillRectangle(new SolidBrush(Settings.SnakeHeadColor), rect);
                }
                else
                {
                    g.FillRectangle(new SolidBrush(Settings.SnakeColor), rect);
                }

                // Draw border
                g.DrawRectangle(new Pen(Color.DarkGreen, 1), rect);
            }
        }
    }

    /// <summary>
    /// Represents the four possible directions
    /// </summary>
    public enum Direction
    {
        Up,
        Down,
        Left,
        Right
    }
}

