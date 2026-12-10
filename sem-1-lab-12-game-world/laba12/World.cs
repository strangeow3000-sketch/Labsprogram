using System;
using System.IO;

public class Player
{
    private const int MaxHealth = 30;

    public int Health { get; private set; }

    public Player()
    {
        Health = MaxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0)
        {
            Health = Math.Max(0, Health - amount);
        }
    }

    public void RestoreHealth(int amount)
    {
        if (amount > 0)
        {
            Health = Math.Min(MaxHealth, Health + amount);
        }
    }
}

public abstract class GameObject
{
    public int X { get; }
    public int Y { get; }

    protected GameObject(int x, int y)
    {
        X = x;
        Y = y;
    }

    public abstract char MapSymbol { get; }

    public abstract string Interact(Player player);
}

public class Monster : GameObject
{
    public Monster(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get { return 'M'; }
    }

    public override string Interact(Player player)
    {
        player.TakeDamage(10);
        return "Монстр нанёс 10 урона";
    }
}

public class Campfire : GameObject
{
    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get { return 'F'; }
    }

    public override string Interact(Player player)
    {
        int oldHealth = player.Health;
        player.RestoreHealth(5);
        int restored = player.Health - oldHealth;

        return restored > 0
            ? $"Костёр восстановил {restored} здоровья"
            : "Костёр не восстановил здоровье";
    }
}

public class Chest : GameObject
{
    private bool _isOpened;

    public Chest(int x, int y) : base(x, y)
    {
    }

    public override char MapSymbol
    {
        get { return _isOpened ? 'c' : 'C'; }
    }

    public override string Interact(Player player)
    {
        if (_isOpened)
        {
            return "Сундук уже открыт";
        }

        _isOpened = true;
        return "Сундук открыт";
    }
}

public class World
{
    private readonly char[,] _terrain;
    private readonly GameObject[,] _objects;

    public Player Player { get; }
    public int Width { get; }
    public int Height { get; }

    private World(int width, int height)
    {
        Width = width;
        Height = height;
        _terrain = new char[height, width];
        _objects = new GameObject[height, width];
        Player = new Player();
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');
        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        World world = new World(width, height);
        bool playerFound = false;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                if (symbol == 'P')
                {
                    if (playerFound)
                    {
                        throw new FormatException("На карте найдено несколько игроков");
                    }

                    world.PlayerX = x;
                    world.PlayerY = y;
                    playerFound = true;
                    world._terrain[y, x] = '.';
                }
                else if (symbol == 'M')
                {
                    world._objects[y, x] = new Monster(x, y);
                    world._terrain[y, x] = '.';
                }
                else if (symbol == 'F')
                {
                    world._objects[y, x] = new Campfire(x, y);
                    world._terrain[y, x] = '.';
                }
                else if (symbol == 'C')
                {
                    world._objects[y, x] = new Chest(x, y);
                    world._terrain[y, x] = '.';
                }
                else
                {
                    world._terrain[y, x] = symbol;
                }
            }
        }

        if (!playerFound)
        {
            throw new FormatException("На карте не найден игрок");
        }

        return world;
    }

    public int PlayerX { get; private set; }
    public int PlayerY { get; private set; }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            return null;
        }

        return _objects[y, x];
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[Height];

        for (int y = 0; y < Height; y++)
        {
            char[] row = new char[Width];

            for (int x = 0; x < Width; x++)
            {
                if (x == PlayerX && y == PlayerY)
                {
                    row[x] = 'P';
                }
                else if (_objects[y, x] != null)
                {
                    row[x] = _objects[y, x].MapSymbol;
                }
                else
                {
                    row[x] = _terrain[y, x];
                }
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}