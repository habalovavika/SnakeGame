namespace SnakeGame;

public class GameState
{
    private int Width { get; }
    private int Height { get; }
    private Direction CurrentDirection { get; set; }
    private Direction NextDirection { get; set; }
    private readonly Random _random = new Random();
    private const int MaxFood = 10;
    private const int InitialSnakeLength = 5;
        
    public List<Position> Snake { get; private set; }
    public List<Position> Food { get; private set; }
    public int Score { get; private set; }
    public bool GameOver { get; private set; }
    public bool ExitRequested { get; set; }
    public int HighScore { get; private set; }

    public GameState(int width, int height)
    {
        Width = width;
        Height = height;
        Snake = [];
        Food = [];
        CurrentDirection = Direction.Right;
        NextDirection = Direction.Right;
        InitializeGame();
    }

    private void InitializeGame()
    {
        var startX = Width / 2;
        var startY = Height / 2;
            
        Snake.Clear();
        for (var i = 0; i < InitialSnakeLength; i++)
        {
            Snake.Add(new Position(startX - i, startY));
        }

        Food.Clear();
        for (var i = 0; i < 3; i++)
        {
            GenerateFood();
        }

        Score = 0;
        GameOver = false;
    }

    public void Update()
    {
        if (GameOver || ExitRequested) return;

        CurrentDirection = NextDirection;

        var head = Snake[0];
        var newHead = CurrentDirection switch
        {
            Direction.Up => new Position(head.X, head.Y - 1),
            Direction.Down => new Position(head.X, head.Y + 1),
            Direction.Left => new Position(head.X - 1, head.Y),
            Direction.Right => new Position(head.X + 1, head.Y),
            _ => head
        };

        if (newHead.X < 0 || newHead.X >= Width || newHead.Y < 0 || newHead.Y >= Height)
        {
            GameOver = true;
            if (Score > HighScore) HighScore = Score;
            return;
        }

        if (Snake.Skip(1).Any(segment => segment.X == newHead.X && segment.Y == newHead.Y))
        {
            GameOver = true;
            if (Score > HighScore) HighScore = Score;
            return;
        }

        Snake.Insert(0, newHead);

        var foodToRemove = Food.FirstOrDefault(f => f.X == newHead.X && f.Y == newHead.Y);
        if (!foodToRemove.Equals(default(Position)))
        {
            Food.Remove(foodToRemove);
            Score++;
            GenerateFood();
                
            while (Food.Count < 3 && Food.Count < MaxFood)
            {
                GenerateFood();
            }
        }
        else
        {
            Snake.RemoveAt(Snake.Count - 1);
        }
    }

    private void GenerateFood()
    {
        if (Food.Count >= MaxFood) return;

        var availablePositions = new List<Position>();
        for (var x = 0; x < Width; x++)
        {
            for (var y = 0; y < Height; y++)
            {
                var pos = new Position(x, y);
                if (!Snake.Contains(pos) && !Food.Contains(pos))
                {
                    availablePositions.Add(pos);
                }
            }
        }

        if (availablePositions.Count > 0)
        {
            var foodPos = availablePositions[_random.Next(availablePositions.Count)];
            Food.Add(foodPos);
        }
    }

    public int CalculateDelay()
    {
        var snakeLength = Snake.Count;
        const int minDelay = 300;
        const int maxDelay = 600;
        const int minLength = 10;
        const int maxLength = 30;

        if (snakeLength <= minLength) return maxDelay;
        if (snakeLength >= maxLength) return minDelay;

        var progress = (double)(snakeLength - minLength) / (maxLength - minLength);
        return maxDelay - (int)((maxDelay - minDelay) * progress);
    }

    public bool TryChangeDirection(Direction newDirection)
    {
        if ((CurrentDirection == Direction.Up && newDirection == Direction.Down) ||
            (CurrentDirection == Direction.Down && newDirection == Direction.Up) ||
            (CurrentDirection == Direction.Left && newDirection == Direction.Right) ||
            (CurrentDirection == Direction.Right && newDirection == Direction.Left))
        {
            return false;
        }

        NextDirection = newDirection;
        return true;
    }
}