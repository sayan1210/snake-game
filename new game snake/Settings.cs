namespace SnakeGame
{
    /// <summary>
    /// Contains all game settings and constants
    /// </summary>
    public static class Settings
    {
        // Grid settings
        public const int GridWidth = 20;
        public const int GridHeight = 20;
        public const int CellSize = 20;

        // Game area dimensions (in cells)
        public const int GameWidth = 30;
        public const int GameHeight = 30;

        // Game speed settings (milliseconds)
        public const int SpeedEasy = 150;
        public const int SpeedMedium = 100;
        public const int SpeedHard = 60;

        // Default speed
        public static int GameSpeed = SpeedMedium;

        // Colors
        public static Color SnakeColor = Color.LimeGreen;
        public static Color SnakeHeadColor = Color.DarkGreen;
        public static Color FoodColor = Color.Red;
        public static Color BackgroundColor = Color.Black;
        public static Color GridColor = Color.DarkGray;
    }
}

