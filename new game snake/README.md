# Snake Game - C# Windows Forms

A complete, professional Snake Game implementation in C# using Windows Forms.

## Features

✅ **Full OOP Design** - Separate classes for Snake, Food, and Settings  
✅ **Smooth Game Loop** - Timer-based game loop for consistent gameplay  
✅ **Keyboard Controls** - Arrow keys for movement, Space for pause  
✅ **Collision Detection** - Wall collisions, self-collisions, and food collisions  
✅ **Score System** - Score tracking with high score persistence  
✅ **Multiple Difficulty Levels** - Easy, Medium, and Hard speed settings  
✅ **Grid-Based Movement** - Clean, pixel-perfect movement  
✅ **Game Over Screen** - Restart functionality  
✅ **Pause Feature** - Press Space to pause/resume  

## Requirements

- .NET 8.0 or later
- Windows OS (Windows Forms requirement)
- Visual Studio 2022 or VS Code with C# extension

## How to Run

### Option 1: Visual Studio
1. Open `SnakeGame.csproj` in Visual Studio
2. Press F5 to build and run

### Option 2: Command Line
```bash
dotnet restore
dotnet build
dotnet run
```

## Controls

- **Arrow Keys** - Move the snake (Up, Down, Left, Right)
- **Space** - Pause/Resume the game
- **Start/Restart Button** - Start a new game or restart after game over

## Game Rules

1. Use arrow keys to control the snake
2. Eat the red food to grow and increase your score
3. Avoid hitting the walls or your own body
4. Each food gives you 10 points
5. The game gets faster as you select higher difficulty levels

## Project Structure

```
SnakeGame/
├── Program.cs              # Application entry point
├── Form1.cs                # Main form with game logic
├── Form1.Designer.cs       # UI designer code
├── Snake.cs                # Snake class with movement and collision logic
├── Food.cs                 # Food class with spawning logic
├── Settings.cs             # Game settings and constants
└── SnakeGame.csproj        # Project file
```

## Customization

You can easily customize the game by modifying `Settings.cs`:
- Change grid size
- Adjust game speed
- Modify colors
- Change cell size

Enjoy playing! 🐍

