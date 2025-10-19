namespace SnakeGame
{
    public static class Program
    {
        private static GameState? _gameState;
        private static GameRenderer? _renderer;
        private static readonly object LockObject = new object();
        private static bool _exitRequested;

        static void Main()
        {
            SetupConsole();
            InitializeGame();

            var inputThread = new Thread(InputHandler);
            var gameThread = new Thread(GameLoop);

            inputThread.Start();
            gameThread.Start();

            gameThread.Join();
            inputThread.Join();

            CleanupConsole();
        }

        private static void SetupConsole()
        {
            Console.CursorVisible = false;
            Console.Title = "Snake Game - Use WASD or Arrow Keys";
            
            try
            {
#pragma warning disable CA1416
                Console.SetWindowSize(80, 25);
#pragma warning restore CA1416
#pragma warning disable CA1416
                Console.SetBufferSize(80, 25);
#pragma warning restore CA1416
            }
            catch (Exception)
            {
                // Ignore if resize error
            }
            
            Console.Clear();
            Console.OutputEncoding = System.Text.Encoding.UTF8;
        }

        private static void CleanupConsole()
        {
            Console.CursorVisible = true;
            Console.ResetColor();
            Console.Clear();
            Console.SetCursorPosition(0, 0);
            Console.WriteLine("Game exited successfully. Press any key to close...");
        }

        private static void InitializeGame()
        {
            _gameState = new GameState(77, 25);
            _renderer = new GameRenderer(_gameState);
        }

        private static void InputHandler()
        {
            while (!_exitRequested)
            {
                if (Console.KeyAvailable)
                {
                    var key = Console.ReadKey(true).Key;
                    
                    lock (LockObject)
                    {
                        if (_gameState!.GameOver && key == ConsoleKey.Escape)
                        {
                            _exitRequested = true;
                            _gameState.ExitRequested = true;
                            break;
                        }

                        switch (key)
                        {
                            case ConsoleKey.UpArrow:
                            case ConsoleKey.W:
                                _gameState.TryChangeDirection(Direction.Up);
                                break;
                            case ConsoleKey.DownArrow:
                            case ConsoleKey.S:
                                _gameState.TryChangeDirection(Direction.Down);
                                break;
                            case ConsoleKey.LeftArrow:
                            case ConsoleKey.A:
                                _gameState.TryChangeDirection(Direction.Left);
                                break;
                            case ConsoleKey.RightArrow:
                            case ConsoleKey.D:
                                _gameState.TryChangeDirection(Direction.Right);
                                break;
                            case ConsoleKey.Escape:
                                _gameState.ExitRequested = true;
                                _exitRequested = true;
                                break;
                            case ConsoleKey.R:
                                if (_gameState.GameOver)
                                {
                                    InitializeGame();
                                }
                                break;
                        }
                    }
                }
                Thread.Sleep(10);
            }
        }

        private static void GameLoop()
        {
            while (!_exitRequested)
            {
                lock (LockObject)
                {
                    if (_gameState!.ExitRequested)
                    {
                        _exitRequested = true;
                        break;
                    }

                    if (!_gameState.GameOver)
                    {
                        _gameState.Update();
                    }
                    
                    _renderer!.Render();
                }

                var delay = _gameState.GameOver ? 50 : _gameState.CalculateDelay();
                Thread.Sleep(delay);
            }
        }
    }
}