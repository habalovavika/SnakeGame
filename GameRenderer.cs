using System.Text;

namespace SnakeGame;

public class GameRenderer(GameState? gameState)
{
    private readonly char[] _buffer = new char[80 * 25];
    private readonly ConsoleColor[] _colorBuffer = new ConsoleColor[80 * 25];
    private readonly StringBuilder _outputBuilder = new(80 * 25 * 2);

    public void Render()
    {
        ClearBuffer();
        DrawBorder();
        DrawSnake();
        DrawFood();
        DrawUi();
        DisplayBuffer();
    }

    private void ClearBuffer()
    {
        Array.Fill(_buffer, ' ');
        Array.Fill(_colorBuffer, ConsoleColor.Gray);
    }

    private void DrawBorder()
    {
        // Верхняя и нижняя граница
        for (var x = 0; x < 80; x++)
        {
            SetBufferChar(x, 0, '█', ConsoleColor.DarkYellow);
            SetBufferChar(x, 24, '█', ConsoleColor.DarkYellow);
        }

        // Левая и правая граница
        for (var y = 0; y < 25; y++)
        {
            SetBufferChar(0, y, '█', ConsoleColor.DarkYellow);
            SetBufferChar(79, y, '█', ConsoleColor.DarkYellow);
        }
    }

    private void DrawSnake()
    {
        for (var i = 0; i < gameState!.Snake.Count; i++)
        {
            var segment = gameState.Snake[i];
            var screenX = segment.X + 2;
            var screenY = segment.Y + 2;

            // Мы находимся внутри игровой зоны
            if (screenX is < 1 or > 78 || screenY is < 1 or > 23) continue;
            if (i == 0)
            {
                SetBufferChar(screenX, screenY, '●', ConsoleColor.Green);
            }
            else
            {
                SetBufferChar(screenX, screenY, '○', ConsoleColor.DarkGreen);
            }
        }
    }

    private void DrawFood()
    {
        foreach (var food in gameState!.Food)
        {
            var screenX = food.X + 2;
            var screenY = food.Y + 2;

            // Еда только внутри игровой зоны
            if (screenX is >= 1 and <= 78 && screenY is >= 1 and <= 23)
            {
                SetBufferChar(screenX, screenY, '♥', ConsoleColor.Red);
            }
        }
    }

    private void DrawUi()
    {
        DrawText(2, 1, $"Score: {gameState!.Score}", ConsoleColor.White);
        DrawText(2, 2, $"High Score: {gameState.HighScore}", ConsoleColor.White);
        DrawText(20, 1, $"Length: {gameState.Snake.Count}", ConsoleColor.Cyan);
        DrawText(20, 2, $"Speed: {gameState.CalculateDelay()}ms", ConsoleColor.Cyan);

        const string controlsText = "Controls: WASD/Arrows - Move | ESC - Exit";
        DrawText(2, 23, controlsText, ConsoleColor.Yellow);

        if (gameState.GameOver)
        {
            var gameOverText = "GAME OVER!";
            var restartText = "Press ESC to exit";
            var finalScore = $"Final Score: {gameState.Score}";
                
            DrawText(40 - gameOverText.Length / 2, 10, gameOverText, ConsoleColor.Red);
            DrawText(40 - restartText.Length / 2, 11, restartText, ConsoleColor.Yellow);
            DrawText(40 - finalScore.Length / 2, 12, finalScore, ConsoleColor.White);
        }

        var snakeLength = gameState.Snake.Count;
        if (snakeLength >= 10)
        {
            const string speedIndicator = "SPEED: ";
            var progressBars = snakeLength switch
            {
                >= 30 => 5,
                >= 25 => 4,
                >= 20 => 3,
                >= 15 => 2,
                _ => 1
            };

            DrawText(50, 1, speedIndicator, ConsoleColor.White);
            for (var i = 0; i < 5; i++)
            {
                DrawText(50 + speedIndicator.Length + i, 1, 
                    i < progressBars ? "■" : "□", 
                    i < progressBars ? ConsoleColor.Red : ConsoleColor.DarkGray);
            }
        }
    }

    private void SetBufferChar(int x, int y, char ch, ConsoleColor color)
    {
        if (x is < 0 or >= 80 || y is < 0 or >= 25) return;
        var index = y * 80 + x;
        _buffer[index] = ch;
        _colorBuffer[index] = color;
    }

    private void DrawText(int x, int y, string text, ConsoleColor color)
    {
        for (var i = 0; i < text.Length && x + i < 79; i++)
        {
            SetBufferChar(x + i, y, text[i], color);
        }
    }

    private void DisplayBuffer()
    {
        Console.SetCursorPosition(0, 0);
        _outputBuilder.Clear();

        var currentColor = ConsoleColor.Gray;
            
        for (var y = 0; y < 25; y++)
        {
            for (var x = 0; x < 80; x++)
            {
                var index = y * 80 + x;
                    
                if (_colorBuffer[index] != currentColor)
                {
                    currentColor = _colorBuffer[index];
                    _outputBuilder.Append("\x1b[0m");
                    _outputBuilder.Append(GetAnsiColorCode(currentColor));
                }
                _outputBuilder.Append(_buffer[index]);
            }
            if (y < 24)
                _outputBuilder.AppendLine();
        }

        _outputBuilder.Append("\x1b[0m");
        Console.Write(_outputBuilder.ToString());
    }

    private static string GetAnsiColorCode(ConsoleColor color)
    {
        return color switch
        {
            ConsoleColor.Black => "\x1b[30m",
            ConsoleColor.DarkBlue => "\x1b[34m",
            ConsoleColor.DarkGreen => "\x1b[32m",
            ConsoleColor.DarkCyan => "\x1b[36m",
            ConsoleColor.DarkRed => "\x1b[31m",
            ConsoleColor.DarkMagenta => "\x1b[35m",
            ConsoleColor.DarkYellow => "\x1b[33m",
            ConsoleColor.Gray => "\x1b[37m",
            ConsoleColor.DarkGray => "\x1b[90m",
            ConsoleColor.Blue => "\x1b[94m",
            ConsoleColor.Green => "\x1b[92m",
            ConsoleColor.Cyan => "\x1b[96m",
            ConsoleColor.Red => "\x1b[91m",
            ConsoleColor.Magenta => "\x1b[95m",
            ConsoleColor.Yellow => "\x1b[93m",
            ConsoleColor.White => "\x1b[97m",
            _ => "\x1b[37m"
        };
    }
}