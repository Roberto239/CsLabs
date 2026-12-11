using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GameReplay;

// Игрок
public class Player
{
    private const int MaxHealth = 30;

    public int Health { get; private set; }

    public Player()
    {
        Health = MaxHealth;
    }

    // Получение урона
    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            throw new ArgumentException("Урон не может быть отрицательным");
        }

        Health = Math.Max(0, Health - damage);
    }

    // Восстановление здоровья
    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Количество восполняемого здоровья не может быть отрицательным");
        }

        Health = Math.Min(MaxHealth, Health + amount);
    }
}

// Базовый класс игровых объектов
public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }

    public abstract char MapSymbol { get; }

    public abstract string Interact(Player player);

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }
}

// Монстр
public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'M';

    public override string Interact(Player player)
    {
        player.TakeDamage(10);

        if (player.Health == 0)
        {
            return $"Монстр атаковал. Здоровье: {player.Health}.";
        }

        return $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
    }
}

// Костёр
public class CampFire : GameObject
{
    public CampFire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol => 'F';

    public override string Interact(Player player)
    {
        int oldHealth = player.Health;

        player.Heal(5);

        int restoredHealth = player.Health - oldHealth;

        if (restoredHealth == 0)
        {
            return "У игрока уже полное здоровье.";
        }

        return $"Костёр восстановил {restoredHealth} здоровья. Здоровье: {player.Health}.";
    }
}

// Сундук
public class Chest : GameObject
{
    private bool _isOpened = false;

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get
        {
            if (_isOpened)
            {
                return 'c';
            }

            return 'C';
        }
    }

    public override string Interact(Player player)
    {
        if (_isOpened)
        {
            return "Сундук уже открыт.";
        }

        _isOpened = true;

        return "Сундук открыт.";
    }
}

// Игровой мир
public class World
{
    public int Width { get; }
    public int Height { get; }
    public Player Player { get; }

    private GameObject?[,] Objects { get; }
    private char[,] Grid { get; }

    private World(
        int width,
        int height,
        Player player,
        GameObject?[,] objects,
        char[,] grid)
    {
        Width = width;
        Height = height;
        Player = player;
        Objects = objects;
        Grid = grid;
    }

    // Загрузка мира из файла
    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);

        string[] proportions = lines[0].Split('|');

        int width = int.Parse(proportions[0]);
        int height = int.Parse(proportions[1]);

        GameObject?[,] objects = new GameObject?[height, width];
        char[,] grid = new char[height, width];

        Player? player = null;

        for (int y = 0; y < height; y++)
        {
            string line = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                char symbol = line[x];

                switch (symbol)
                {
                    case 'M':
                        objects[y, x] = new Monster(x, y);
                        grid[y, x] = '.';
                        break;

                    case 'F':
                        objects[y, x] = new CampFire(x, y);
                        grid[y, x] = '.';
                        break;

                    case 'C':
                        objects[y, x] = new Chest(x, y);
                        grid[y, x] = '.';
                        break;

                    case 'P':
                        if (player != null)
                        {
                            throw new FormatException("На карте несколько игроков");
                        }

                        player = new Player();
                        grid[y, x] = 'P';
                        break;

                    default:
                        grid[y, x] = symbol;
                        break;
                }
            }
        }

        if (player == null)
        {
            throw new FormatException("Игрок не найден на карте");
        }

        return new World(width, height, player, objects, grid);
    }

    // Поиск объекта по координатам
    public GameObject? FindAt(int x, int y)
    {
        if (x >= Width || y >= Height || x < 0 || y < 0)
        {
            return null;
        }

        return Objects[y, x];
    }

    // Получение строк карты
    public List<string> GetMapRows()
    {
        List<string> rows = new List<string>(Height);

        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];

            for (int x = 0; x < Width; x++)
            {
                if (Objects[y, x] != null)
                {
                    row[x] = Objects[y, x]!.MapSymbol;
                }
                else
                {
                    row[x] = Grid[y, x];
                }
            }

            rows.Add(new string(row));
        }

        return rows;
    }
}

// Метод расширения для журнала
public static class StringBuilderExtensions
{
    public static void AppendGameEvent(
        this StringBuilder sb,
        int step,
        int x,
        int y,
        string result)
    {
        sb.AppendLine($"Ход {step} | ({x}, {y}) | {result}");
    }
}

// Игровой сеанс
public class GameSession : IReplaySession
{
    private World _world { get; }

    public List<ReplayCell> Targets { get; }

    private int _completedSteps = 0;

    private ReplayCell? _lastTarget = null;

    private StringBuilder Log { get; } = new StringBuilder();

    public GameSession(string worldPath, string interactionsPath)
    {
        _world = World.Load(worldPath);

        Targets = ParseInteractions(interactionsPath);
    }

    // Загрузка координат действий
    private static List<ReplayCell> ParseInteractions(string interactionsPath)
    {
        List<ReplayCell> result = new List<ReplayCell>();

        foreach (string line in File.ReadAllLines(interactionsPath))
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] cellInfo = line.Split('|');

            result.Add(new ReplayCell(
                int.Parse(cellInfo[0]),
                int.Parse(cellInfo[1])));
        }

        return result;
    }

    // Получение текущего состояния игры
    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            Targets.Count,
            _lastTarget,
            Log.ToString());
    }

    // Выполнение одного хода
    public void Step()
    {
        if (_completedSteps >= Targets.Count)
        {
            return;
        }

        ReplayCell target = Targets[_completedSteps];

        _completedSteps++;

        _lastTarget = target;

        GameObject? currentObject = _world.FindAt(target.X, target.Y);

        string result;

        if (currentObject != null)
        {
            result = currentObject.Interact(_world.Player);
        }
        else
        {
            result = "Объект для взаимодействия отсутствует.";
        }

        Log.AppendGameEvent(
            _completedSteps,
            target.X,
            target.Y,
            result);

        // После последнего хода сохраняем журнал
        if (_completedSteps == Targets.Count)
        {
            Log.AppendLine($"Итоговое здоровье: {_world.Player.Health}.");

            File.WriteAllText("game.log", Log.ToString());
        }
    }
}

// Запуск проигрывателя
internal static class Program
{
    private static void Main()
    {
        ReplayScreen.Run(
            new GameSession("world.txt", "interactions.txt"));
    }
}